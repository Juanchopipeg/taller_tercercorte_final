using Granja.Domain.Enums;

namespace Granja.Domain.Exceptions;

/// <summary>Base de los errores de negocio.</summary>
public abstract class DomainException(string message) : Exception(message);

/// <summary>Datos que incumplen una regla (HTTP 400).</summary>
public class ReglaNegocioException(string message) : DomainException(message);

/// <summary>El recurso solicitado no existe (HTTP 404).</summary>
public class RecursoNoEncontradoException(string message) : DomainException(message);

/// <summary>La operación choca con el estado actual (HTTP 409).</summary>
public class ConflictoException(string message) : DomainException(message);

public class InventarioInsuficienteException(TipoProducto tipo, decimal solicitado, decimal disponible)
    : ConflictoException(
        $"Inventario insuficiente de {tipo}: se pidieron {solicitado} y hay {disponible} sin vencer.");

public class LecheInsuficienteException(DateOnly fecha, decimal solicitados, decimal disponibles)
    : ConflictoException(
        $"Leche insuficiente el {fecha:yyyy-MM-dd}: se pidieron {solicitados} L y quedan {disponibles} L.");

public class ProduccionDuplicadaException(DateOnly fecha, int numeroVaca)
    : ConflictoException(
        $"La producción de la vaca {numeroVaca} ya fue registrada el {fecha:yyyy-MM-dd}.");
