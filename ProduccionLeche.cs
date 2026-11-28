using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

/// <summary>Leche de un día: ordeños por vaca y litros ya transformados.</summary>
public class ProduccionLeche
{
    private readonly List<OrdenoVaca> _ordenos = [];

    private ProduccionLeche() { }

    public ProduccionLeche(DateOnly fecha) => Fecha = fecha;

    public int Id { get; private set; }
    public DateOnly Fecha { get; private set; }
    public decimal LitrosTransformados { get; private set; }
    public IReadOnlyCollection<OrdenoVaca> Ordenos => _ordenos;

    public decimal LitrosProducidos => _ordenos.Sum(o => o.Litros);
    public decimal LitrosDisponibles => LitrosProducidos - LitrosTransformados;

    public void RegistrarOrdeno(Vaca vaca, decimal litros)
    {
        if (!vaca.Activa)
            throw new ReglaNegocioException($"La vaca {vaca.Numero} no está activa.");
        if (litros <= 0)
            throw new ReglaNegocioException("Los litros deben ser mayores que cero.");
        if (_ordenos.Any(o => o.Vaca == vaca || (vaca.Id != 0 && o.VacaId == vaca.Id)))
            throw new ProduccionDuplicadaException(Fecha, vaca.Numero);

        _ordenos.Add(new OrdenoVaca(vaca, litros));
    }

    public void Transformar(decimal litros)
    {
        if (litros <= 0)
            throw new ReglaNegocioException("Los litros a transformar deben ser mayores que cero.");
        if (litros > LitrosDisponibles)
            throw new LecheInsuficienteException(Fecha, litros, LitrosDisponibles);

        LitrosTransformados += litros;
    }
}
