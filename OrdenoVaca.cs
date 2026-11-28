namespace Granja.Domain.Entities;

public class OrdenoVaca
{
    private OrdenoVaca() { }

    internal OrdenoVaca(Vaca vaca, decimal litros)
    {
        Vaca = vaca;
        VacaId = vaca.Id;
        Litros = litros;
    }

    public int Id { get; private set; }
    public int VacaId { get; private set; }
    public Vaca? Vaca { get; private set; }
    public decimal Litros { get; private set; }
}
