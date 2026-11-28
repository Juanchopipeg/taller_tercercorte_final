using Granja.Domain.Enums;
using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

/// <summary>Configuración de la granja: sus vacas (n), litros por vaca (l) y parámetros por producto.</summary>
public class Granja
{
    private readonly List<Vaca> _vacas = [];
    private readonly List<ParametroProducto> _parametros = [];

    public int Id { get; private set; }
    public decimal LitrosPorVaca { get; private set; }
    public IReadOnlyCollection<Vaca> Vacas => _vacas;
    public IReadOnlyCollection<ParametroProducto> Parametros => _parametros;
    public int NumeroVacas => _vacas.Count(v => v.Activa);

    public void Configurar(int numeroVacas, decimal litrosPorVaca)
    {
        if (numeroVacas <= 0)
            throw new ReglaNegocioException("El número de vacas debe ser mayor que cero.");
        if (litrosPorVaca <= 0)
            throw new ReglaNegocioException("Los litros por vaca deben ser mayores que cero.");

        LitrosPorVaca = litrosPorVaca;
        AjustarVacas(numeroVacas);
    }

    public void ConfigurarProducto(TipoProducto tipo, decimal litrosPorUnidad, int vidaUtilDias, decimal precio)
    {
        var parametro = _parametros.FirstOrDefault(p => p.Tipo == tipo);
        if (parametro is null)
            _parametros.Add(new ParametroProducto(tipo, litrosPorUnidad, vidaUtilDias, precio));
        else
            parametro.Actualizar(litrosPorUnidad, vidaUtilDias, precio);
    }

    public ParametroProducto ObtenerParametro(TipoProducto tipo) =>
        _parametros.FirstOrDefault(p => p.Tipo == tipo)
        ?? throw new RecursoNoEncontradoException($"No hay parámetros configurados para {tipo}.");

    // Las vacas sobrantes se desactivan (no se borran) para conservar su historial.
    private void AjustarVacas(int cantidad)
    {
        for (var numero = _vacas.Count + 1; numero <= cantidad; numero++)
            _vacas.Add(new Vaca(numero));

        foreach (var vaca in _vacas)
            vaca.CambiarEstado(vaca.Numero <= cantidad);
    }
}
