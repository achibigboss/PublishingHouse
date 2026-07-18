using Dapper;
using System.Data;

namespace PublishingHouse.Repositories;

internal abstract class BaseRepository<T>
{
    private string isActives = "IsActives";
    private string createDate = "CreateDate";
    private string updateDate = "UpdateDate";


    protected readonly IDbConnection _connection;
    private string _entityName;
    private string _idPropertyName;

    public BaseRepository(IDbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _entityName = typeof(T).Name;
        _idPropertyName = $"{_entityName}Id";
    }

    public virtual T GetById(object id)
    {
        ArgumentNullException.ThrowIfNull(id);

        return _connection.QuerySingle<T>(
            $"sp_{_entityName}GetById",
            new { Id = id},
            commandType: CommandType.StoredProcedure);
    }

    public virtual IEnumerable<T> GetAll()
    {
        return _connection.Query<T>(
            $"sp_{_entityName}GetAll",
            commandType: CommandType.StoredProcedure);
    }

    public virtual int Insert(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DynamicParameters parameters = new DynamicParameters();
        foreach (var prop in typeof(T).GetProperties()
            .Where(p => p.Name != _idPropertyName
                      && p.Name != isActives
                      && p.Name != createDate
                      && p.Name != updateDate))
        {
            parameters.Add(prop.Name,prop.GetValue(entity));
        }
        parameters.Add(_idPropertyName, dbType: DbType.Int32, direction: ParameterDirection.Output);

        _connection.Execute(
            $"sp_{_entityName}Insert",
            parameters,
            commandType: CommandType.StoredProcedure);
        return parameters.Get<int>(_idPropertyName);
    }

    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DynamicParameters parameters = new DynamicParameters();
        foreach (var prop in typeof(T).GetProperties()
            .Where(p => p.Name != createDate
                     && p.Name != updateDate
                     && p.Name != isActives))
        {
            parameters.Add(prop.Name, prop.GetValue(entity));
        }

        _connection.Execute(
            $"sp_{_entityName}Update",
            parameters,
            commandType: CommandType.StoredProcedure);
    }

    public virtual void Delete(object Id)
    {
        _connection.Execute(
            $"sp_{_entityName}Delete",
            new {Id = Id},
            commandType: CommandType.StoredProcedure);
    }
}
