using Granja.Domain.Exceptions;

namespace Granja.Services.Validation;

public static class Cantidades
{
    public const int Decimales = 3;

    public static void ValidarDecimales(decimal valor)
    {
        if (decimal.Round(valor, Decimales) != valor)
            throw new ReglaNegocioException($"Las cantidades admiten máximo {Decimales} decimales.");
    }

    public static void ValidarRango(DateOnly? desde, DateOnly? hasta)
    {
        if (desde > hasta)
            throw new ReglaNegocioException("'desde' no puede ser posterior a 'hasta'.");
    }
}
