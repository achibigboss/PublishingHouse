using PublishingHouse.DTO;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class CountryRepository : BaseRepository<Country>
{
    public CountryRepository(IDbConnection connection)
        : base(connection) { }
}
