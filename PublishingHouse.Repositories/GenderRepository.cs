using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.Repositories;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class GenderRepository : BaseRepository<Gender>,IGenderRepository
{
    public GenderRepository(IDbConnection connection, Func<IDbTransaction> getTransaction)
        : base(connection,getTransaction) { }
}
