using PublishingHouse.Services.Interfaces.Repositories;
using System.Data;

namespace PublishingHouse.Repositories.UOF;

public static class UnitOfWorkFactory
{
    public static IUnitOfWork Create(IDbConnection connection)
        => new UnitOfWork(connection);
}
