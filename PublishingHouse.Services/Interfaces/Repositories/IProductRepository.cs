using PublishingHouse.DTO;

namespace PublishingHouse.Services.Interfaces.Repositories;

public interface IProductRepository : IBaseRepository<Product>
{
    void AddAuthor(int productId, int authorId);
    void RemoveAuthor(int productId, int authorId);
    ProductWithAuthors GetByIdWithAuthors(int productId);
    void Publish(int productId);
}
