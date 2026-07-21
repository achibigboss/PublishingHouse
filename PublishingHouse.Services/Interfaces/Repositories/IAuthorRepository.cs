using PublishingHouse.DTO;

namespace PublishingHouse.Services.Interfaces.Repositories;

public interface IAuthorRepository : IBaseRepository<Author>
{
    void AddBook(int authorId, int productId);
    void RemoveBook(int authorId, int productId);
    AuthorWithBooks GetByIdWithBooks(int authorId);
}
