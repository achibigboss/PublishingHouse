using System.Data;
using PublishingHouse.Services.Interfaces.Repositories;

namespace PublishingHouse.Repositories;
// add transaction and factoryUOF and Disposeble patern
internal sealed class UnitOfWork //: IDisposable
{
    private IDbConnection _connection;

    private Lazy<IAuthorRepository> _authorRepository;
    private Lazy<ICityRepository> _cityRepository;
    private Lazy<ICountryRepository> _countryRepository;
    private Lazy<IGenderRepository> _genderRepository;
    private Lazy<IProductRepository> _productRepository;
    private Lazy<IProductTypeRepository> _productTypeRepository;
    private Lazy<IPublisherRepository> _publisherRepository;

    public UnitOfWork(IDbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _authorRepository = new Lazy<IAuthorRepository>(() => new AuthorRepository(_connection));
        _cityRepository = new Lazy<ICityRepository>(() => new CityRepository(_connection));
        _countryRepository = new Lazy<ICountryRepository>(() => new CountryRepository(_connection));
        _genderRepository = new Lazy<IGenderRepository>(()=> new GenderRepository(_connection));
        _productRepository = new Lazy<IProductRepository>(() => new ProductRepository(_connection));
        _productTypeRepository = new Lazy<IProductTypeRepository>(() => new ProductTypeRepository(_connection));
        _publisherRepository = new Lazy<IPublisherRepository>(() => new PublisherRepository(_connection));
    }

    private T GetRepository<T>(Lazy<T> repository) where T : class
    {
        return repository.Value;
    }

    public IAuthorRepository AuthorRepository => GetRepository(_authorRepository);
    public ICityRepository CityRepository => GetRepository(_cityRepository);
    public ICountryRepository CountryRepository => GetRepository(_countryRepository);
    public IGenderRepository GenderRepository => GetRepository(_genderRepository);
    public IProductRepository ProductRepository => GetRepository(_productRepository);
    public IProductTypeRepository ProductTypeRepository => GetRepository(_productTypeRepository);
    public IPublisherRepository PublisherRepository => GetRepository(_publisherRepository);
}
