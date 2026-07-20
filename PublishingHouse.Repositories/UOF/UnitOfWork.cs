using System.Data;
using PublishingHouse.Services.Interfaces.Repositories;

namespace PublishingHouse.Repositories.UOF;

internal sealed class UnitOfWork : IUnitOfWork,IDisposable
{
    private IDbConnection _connection;
    private IDbTransaction _transaction;
    private bool _disposed = false;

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
        _authorRepository = new Lazy<IAuthorRepository>(() => new AuthorRepository(_connection,() => _transaction));
        _cityRepository = new Lazy<ICityRepository>(() => new CityRepository(_connection, () => _transaction));
        _countryRepository = new Lazy<ICountryRepository>(() => new CountryRepository(_connection, () => _transaction));
        _genderRepository = new Lazy<IGenderRepository>(()=> new GenderRepository(_connection,() => _transaction));
        _productRepository = new Lazy<IProductRepository>(() => new ProductRepository(_connection, () => _transaction));
        _productTypeRepository = new Lazy<IProductTypeRepository>(() => new ProductTypeRepository(_connection, () => _transaction));
        _publisherRepository = new Lazy<IPublisherRepository>(() => new PublisherRepository(_connection, () => _transaction));
    }

    private T GetRepository<T>(Lazy<T> repository) where T : class // static gadaakete
    {
        ThrowIfDisposed();
        return repository.Value;
    }

    public IAuthorRepository AuthorRepository => GetRepository(_authorRepository);
    public ICityRepository CityRepository => GetRepository(_cityRepository);
    public ICountryRepository CountryRepository => GetRepository(_countryRepository);
    public IGenderRepository GenderRepository => GetRepository(_genderRepository);
    public IProductRepository ProductRepository => GetRepository(_productRepository);
    public IProductTypeRepository ProductTypeRepository => GetRepository(_productTypeRepository);
    public IPublisherRepository PublisherRepository => GetRepository(_publisherRepository);

    public void OpenConnection()
    {
        ThrowIfDisposed();
        if(_connection.State != ConnectionState.Open)
            _connection.Open();
    }

    public void CloseConnection()
    {
        ThrowIfDisposed();
        if(_connection.State == ConnectionState.Closed)
            _connection.Close();
    }

    public IDbTransaction BeginTransaction()
    {
        ThrowIfDisposed();
        if (_connection.State != ConnectionState.Open)
            throw new InvalidOperationException("Connection must be open to begin a transaction.");

        _transaction = _connection.BeginTransaction();
        return _transaction;
    }

    public void Commit()
        => HandleTransaction(() => _transaction?.Commit());

    public void Rollback()
        => HandleTransaction(() => _transaction?.Rollback());

    private void HandleTransaction(Action action)
    {
        ThrowIfDisposed();
        if(_transaction == null)
        {
            throw new InvalidOperationException("No active transaction.");
        }

        try
        {
            action();
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            _transaction?.Dispose();
            if (_connection.State != ConnectionState.Closed)
                _connection.Close();
            _connection.Dispose();

        }
        _disposed = true;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(UnitOfWork));
    }

    ~UnitOfWork()
    {
        Dispose(false);
    }
}
