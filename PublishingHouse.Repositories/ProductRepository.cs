using Dapper;
using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.Repositories;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(IDbConnection connection, Func<IDbTransaction> getTransaction)
        : base(connection, getTransaction) { }

    public override int Insert(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parameters = new DynamicParameters();
        parameters.Add("ProductName", entity.ProductName);
        parameters.Add("Annotation", entity.Annotation);
        parameters.Add("ProductTypeId", entity.ProductTypeId);
        parameters.Add("Isbn", entity.Isbn);
        parameters.Add("ReleaseDate", entity.ReleaseDate);
        parameters.Add("PublisherId", entity.PublisherId);
        parameters.Add("PageCount", entity.PageCount);
        parameters.Add("Address", entity.Address);
        parameters.Add("ProductId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        _connection.Execute(
            "sp_ProductInsert",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);

        return parameters.Get<int>("ProductId");
    }

    public override void Update(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parameters = new DynamicParameters();
        parameters.Add("ProductId", entity.ProductId);
        parameters.Add("ProductName", entity.ProductName);
        parameters.Add("Annotation", entity.Annotation);
        parameters.Add("Isbn", entity.Isbn);
        parameters.Add("ReleaseDate", entity.ReleaseDate);
        parameters.Add("PageCount", entity.PageCount);
        parameters.Add("Address", entity.Address);

        _connection.Execute(
            "sp_ProductUpdate",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    public void AddAuthor(int productId, int authorId)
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

    public void RemoveAuthor(int productId, int authorId)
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

    public ProductWithAuthors GetByIdWithAuthors(int productId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("Id", productId);

        using var multi = _connection.QueryMultiple(
            "sp_ProductGetByIdWithAuthors",
            parameters,
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);

        ProductWithAuthors product = multi.ReadSingle<ProductWithAuthors>();
        product.Authors = multi.Read<Author>().ToList();

        return product;
    }

    public void Publish(int productId)
    {
        _connection.Execute(
            "sp_ProductPublish",
            new {Id = productId},
            transaction: _getTransaction(),
            commandType: CommandType.StoredProcedure);
    }
}
