using Dapper;
using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.Repositories;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class AuthorRepository : BaseRepository<Author>, IAuthorRepository
{
    public AuthorRepository(IDbConnection connection, Func<IDbTransaction> getTransaction)
        : base(connection, getTransaction) { }

    public override int Insert(Author entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DynamicParameters parameter = new DynamicParameters();
        parameter.Add("FirstName", entity.FirstName);
        parameter.Add("LastName", entity.LastName);
        parameter.Add("GenderId", entity.GenderId);
        parameter.Add("IdNumber", entity.IdNumber);
        parameter.Add("Birthdate", entity.BirthDay);
        parameter.Add("CityId", entity.Cityid);
        parameter.Add("CountryId", entity.CountryId);
        parameter.Add("PhoneNumber", entity.PhoneNumber);
        parameter.Add("Email", entity.Email);
        parameter.Add("AuthorId", entity.AuthorId, DbType.Int32, direction: ParameterDirection.Output);

        _connection.Execute(
            "sp_AuthorInsert",
            parameter,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);

        return parameter.Get<int>("AuthorId");
    }

    public override void Update(Author entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        DynamicParameters parameter = new DynamicParameters();
        parameter.Add("AuthorId", entity.AuthorId);
        parameter.Add("FirstName", entity.FirstName);
        parameter.Add("LastName", entity.LastName);
        parameter.Add("IdNumber", entity.IdNumber);
        parameter.Add("Birthdate", entity.BirthDay);
        parameter.Add("CityId", entity.Cityid);
        parameter.Add("PhoneNumber", entity.PhoneNumber);
        parameter.Add("Email", entity.Email);

        _connection.Execute(
            "sp_AuthorUpdate",
            parameter,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }
}
