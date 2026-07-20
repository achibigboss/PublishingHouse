using Dapper;
using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.Repositories;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class PublisherRepository : BaseRepository<Publisher>, IPublisherRepository
{
    public PublisherRepository(IDbConnection connection, Func<IDbTransaction> getTransaction)
        : base(connection, getTransaction) { }

    public override int Insert(Publisher entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parameters = new DynamicParameters();
        parameters.Add("Name", entity.Name);
        parameters.Add("PublisherId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        _connection.Execute(
            "sp_PublisherInsert",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);

        return parameters.Get<int>("PublisherId");
    }

    public override void Update(Publisher entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parameters = new DynamicParameters();
        parameters.Add("PublisherId", entity.PublisherId);
        parameters.Add("Name", entity.Name);

        _connection.Execute(
            "sp_PublisherUpdate",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }
}
