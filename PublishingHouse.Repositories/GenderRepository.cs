using PublishingHouse.DTO;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class GenderRepository : BaseRepository<Gender>
{
    public GenderRepository(IDbConnection connection)
        : base(connection) { }
}
