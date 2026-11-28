using Granja.Domain.Interfaces;

namespace Granja.Infrastructure.Data;

public class UnitOfWork(GranjaDbContext context) : IUnitOfWork
{
    // SaveChanges de EF Core ejecuta todos los cambios dentro de una transacción.
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}
