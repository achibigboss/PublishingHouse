using Dapper;
using System.Data;

namespace PublishingHouse.Repositories;

internal abstract class BaseRepository<T>
{
    protected readonly IDbConnection _connection;
    private string _entityName;

    public BaseRepository(IDbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _entityName = typeof(T).Name;
    }

    public T GetById(object id)
    {
        return _connection.QuerySingle<T>(
            $"sp_{_entityName}GetById",
            new { Id = id},
            commandType: CommandType.StoredProcedure);
    }

    public IEnumerable<T> GetAll(object entity)
    {
        return _connection.Query<T>(
            $"sp_{_entityName}GetAll",
            commandType: CommandType.StoredProcedure);
    }

    public int Insert(T entity)
    {

    }

}
