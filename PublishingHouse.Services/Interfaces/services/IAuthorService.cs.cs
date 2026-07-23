using PublishingHouse.DTO;

namespace PublishingHouse.Services.Interfaces.services;

public interface IAuthorService
{
    Author GetById(int authorId);
    public void Delete(int authorId);
    void AddBook(int authorId, int productId);
    void RemoveBook(int authorId, int productId);
    void Update(Author entity);
    AuthorWithBooks GetByIdWithBooks(int authorId);
    int Create(Author entity);
    //TODO: add GetAll
}
