using PublishingHouse.DTO;

namespace PublishingHouse.Services.Interfaces.services;

public interface IProductService
{
    int Create(Product entity);
    void Archive(int productId);
    void Publish(int productId);
    ProductWithAuthors GetByIdWithAuthors(int productId);
}
