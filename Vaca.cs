namespace Granja.Domain.Entities;

public class Vaca
{
    private Vaca() { }

    internal Vaca(int numero)
    {
        Numero = numero;
        Nombre = $"Vaca {numero}";
        Activa = true;
    }

    public int Id { get; private set; }
    public int Numero { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public bool Activa { get; private set; }

    internal void CambiarEstado(bool activa) => Activa = activa;
}
