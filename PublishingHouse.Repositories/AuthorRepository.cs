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
        parameter.Add("BirthDay", entity.BirthDay);
        parameter.Add("CityId", entity.CityId);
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
        parameter.Add("BirthDay", entity.BirthDay);
        parameter.Add("PhoneNumber", entity.PhoneNumber);
        parameter.Add("Email", entity.Email);

        _connection.Execute(
            "sp_AuthorUpdate",
            parameter,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    public void AddBook(int authorId, int productId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("AuthorId", authorId);
        parameters.Add("ProductId", productId);

        _connection.Execute(
            "sp_AuthorAddBook",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    public void RemoveBook(int authorId, int productId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("AuthorId", authorId);
        parameters.Add("ProductId", productId);

        _connection.Execute(
            "sp_AuthorRemoveBook",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    public AuthorWithBooks GetByIdWithBooks(int authorId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("Id", authorId);

        using var multi = _connection.QueryMultiple(
            "sp_AuthorGetByIdWithBooks",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);

        AuthorWithBooks author = multi.ReadSingle<AuthorWithBooks>();
        author.Books = multi.Read<Product>().ToList();

        return author;
    }
}
