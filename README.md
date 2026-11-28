# Granja lechera — API Web en .NET 10

Producción de leche, inventario por lotes, ventas FIFO y reportes.

## Cómo ejecutar

Requiere el SDK de .NET 10. Desde la carpeta de `Granja.sln`:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version "10.*"

# Solo la primera vez: genera la migración inicial
dotnet ef migrations add Inicial --project Granja.Infrastructure --startup-project Granja.Web --output-dir Data/Migrations

dotnet test
dotnet run --project Granja.Web
```

- Swagger: <http://localhost:5080/swagger>
- Colección de pruebas: `Granja.Web/Granja.Web.http` (usar una base nueva; borrar `granja.db` para reiniciar).
- La base se crea al arrancar. Los valores iniciales salen de `GranjaInicial` en `appsettings.json`
  y solo se usan si la base está vacía; después se cambian con `PUT /api/granja`.
- AutoMapper 16 muestra una advertencia de licencia en consola si no se configura una clave.

## Arquitectura

| Proyecto | Contenido | Referencia a |
|---|---|---|
| Granja.Domain | Entidades, reglas, excepciones, interfaces | nada |
| Granja.Infrastructure | EF Core (SQLite), repositorios, UnitOfWork, SystemClock | Domain |
| Granja.Services | Casos de uso, DTOs, AutoMapper, FIFO | Domain |
| Granja.Web | Controllers, errores, Swagger, composición | Services, Infrastructure |
| Granja.Tests | xUnit sobre SQLite en memoria | Services, Infrastructure |

## Modelo de dominio

| Entidad | Atributos principales |
|---|---|
| Granja | Id, LitrosPorVaca (l), NumeroVacas (n), Vacas, Parametros |
| Vaca | Id, Numero, Nombre, Activa |
| ParametroProducto | Tipo, LitrosPorUnidad, VidaUtilDias, Precio |
| ProduccionLeche | Fecha, Ordenos, LitrosProducidos, LitrosTransformados |
| OrdenoVaca | VacaId, Litros |
| LoteProducto | Tipo, FechaProduccion, FechaVencimiento, LitrosUsados, CantidadInicial, CantidadDisponible, CantidadDanada |
| Venta | Fecha, Tipo, Cantidad, PrecioUnitario, Total, Detalles |
| VentaDetalle | LoteId, FechaProduccion, Cantidad |

El inventario *I* es el conjunto de lotes. Queso y yogurt se distinguen con el enum `TipoProducto`
porque solo difieren en parámetros, no en comportamiento.

## Endpoints

| Método | Ruta | Respuestas |
|---|---|---|
| GET / PUT | `/api/granja` | 200, 400 |
| GET | `/api/granja/vacas` | 200 |
| POST | `/api/produccion` | 201, 400, 404, 409 |
| GET | `/api/produccion/{fecha}` | 200, 404 |
| POST | `/api/produccion/transformaciones` | 201, 400, 404, 409 |
| GET | `/api/inventario?tipo=&fecha=` | 200 |
| POST | `/api/inventario/procesar-vencimientos` | 200, 400 |
| POST | `/api/ventas` | 201, 400, 409 |
| GET | `/api/ventas`, `/api/ventas/{id}` | 200, 404 |
| GET | `/api/reportes/ventas?desde=&hasta=&tipo=` | 200, 400 |
| GET | `/api/reportes/leche-diaria?desde=&hasta=` | 200, 400 |
| GET | `/api/reportes/producto-diario?desde=&hasta=` | 200, 400 |
| GET | `/api/reportes/producto-total` | 200 |
| GET | `/api/reportes/producto-danado?desde=&hasta=` | 200, 400 |
| GET | `/api/reportes/vacas?desde=&hasta=` | 200, 400 |

## Decisiones de diseño (para la sustentación)

- **Reglas en el dominio.** `LoteProducto` decide vencimiento y descuento; `ProduccionLeche` impide
  ordeños duplicados y transformar más leche de la disponible.
- **Atomicidad.** La venta valida existencias antes de modificar y guarda todo con un solo
  `SaveChangesAsync`, que EF Core ejecuta en una transacción.
- **FIFO.** Orden por fecha de producción (desempate por Id). Se excluyen lotes vencidos y lotes
  producidos después de la fecha de venta.
- **Vencimiento.** Un lote se puede vender el mismo día en que vence (vencido si `fecha > vencimiento`).
- **Dañados.** El reporte muestra lo marcado al procesar vencimientos y filtra por fecha de vencimiento.
- **Reporte de vacas.** Promedio diario por vaca comparado con el promedio de esos promedios;
  los empates en máximo o mínimo se listan todos.
- **Producción por vaca.** Sin `ordenos`, cada vaca activa produce *l* (total n × l). Con `ordenos`
  se registran litros distintos por vaca.
- **Reducir n** desactiva las vacas sobrantes sin borrar su historial.
- **Cantidades** con máximo 3 decimales; el rendimiento se trunca para no crear producto de más.
- **SQLite y decimales.** Se guardan como texto, así que las comparaciones y sumas de cantidades
  se hacen en memoria.
- **Dependencias.** Services depende de las interfaces del dominio y no de Infrastructure.

## Diferencias dentro del enunciado

El diagrama de la sección 5 dice 1 L = 150 g de queso y vencimiento de 2 semanas; la tabla 2.1 y
el escenario de la sección 8 usan 10 L = 1 kg, 30 días (queso) y 15 días (yogurt). Se usan estos
últimos y son configurables (150 g por litro equivale a `litrosPorUnidad = 6.667`).
