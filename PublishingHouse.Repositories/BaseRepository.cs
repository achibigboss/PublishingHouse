using Dapper;
using System.Data;
using PublishingHouse.Services.Interfaces.Repositories;

namespace PublishingHouse.Repositories;

internal abstract class BaseRepository<T> : IBaseRepository<T>
{
    private const string createDate = "CreateDate";
    private const string updateDate = "UpdateDate";


    protected readonly IDbConnection _connection;
    protected readonly Func<IDbTransaction> _getTransaction;
    private string _entityName;
    private string _idPropertyName;

    public BaseRepository(IDbConnection connection,Func<IDbTransaction> getTransaction)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _getTransaction = getTransaction ?? throw new ArgumentNullException(nameof(getTransaction));
        _entityName = typeof(T).Name;
        _idPropertyName = $"{_entityName}Id";
    }

    public virtual T GetById(object id)
    {
        ArgumentNullException.ThrowIfNull(id);

        return _connection.QuerySingle<T>(
            $"sp_{_entityName}GetById",
            new { Id = id},
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    public virtual IEnumerable<T> GetAll()
    {
        return _connection.Query<T>(
            $"sp_{_entityName}GetAll",
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    public virtual int Insert(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DynamicParameters parameters = new DynamicParameters();
        foreach (var prop in typeof(T).GetProperties()
            .Where(p => p.Name != _idPropertyName
                      && p.Name != createDate
                      && p.Name != updateDate))
        {
            parameters.Add(prop.Name,prop.GetValue(entity));
        }
        parameters.Add(_idPropertyName, dbType: DbType.Int32, direction: ParameterDirection.Output);

        _connection.Execute(
            $"sp_{_entityName}Insert",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
        return parameters.Get<int>(_idPropertyName);
    }

    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DynamicParameters parameters = new DynamicParameters();
        foreach (var prop in typeof(T).GetProperties()
            .Where(p => p.Name != createDate
                     && p.Name != updateDate))
        {
            parameters.Add(prop.Name, prop.GetValue(entity));
        }

        _connection.Execute(
            $"sp_{_entityName}Update",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    public virtual void Delete(object Id)
    {
        _connection.Execute(
            $"sp_{_entityName}Delete",
            new {Id = Id},
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }
}
