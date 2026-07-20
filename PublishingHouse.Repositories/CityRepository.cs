using Dapper;
using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.Repositories;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class CityRepository : BaseRepository<City>, ICityRepository
{
    public CityRepository(IDbConnection connection, Func<IDbTransaction> getTransaction)
        : base(connection, getTransaction) { }

    public override int Insert(City entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parameters = new DynamicParameters();
        parameters.Add("CountryId", entity.CountryId);
        parameters.Add("Name", entity.Name);
        parameters.Add("CityId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        _connection.Execute(
            "sp_cityInsert",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
        return parameters.Get<int>("CityId");
    }

    public override void Update(City entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parameters = new DynamicParameters();
        parameters.Add("CityId", entity.CityId);
        parameters.Add("Name", entity.Name);


        _connection.Execute(
            "sp_cityUpdate",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }
}
