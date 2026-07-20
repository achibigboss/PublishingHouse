using System.Data;

namespace PublishingHouse.Services.Interfaces.Repositories;

public interface IUnitOfWork
{
    public IAuthorRepository AuthorRepository { get; }
    public ICityRepository CityRepository { get; }
    public ICountryRepository CountryRepository { get; }
    public IGenderRepository GenderRepository { get; }
    public IProductRepository ProductRepository { get; }
    public IProductTypeRepository ProductTypeRepository { get; }
    public IPublisherRepository PublisherRepository { get; }

    public void OpenConnection();
    public void CloseConnection();
    public IDbTransaction BeginTransaction();
    public void Commit();
    public void Rollback();
}
