using Microsoft.Data.SqlClient;
using PublishingHouse.Repositories.UOF;
using PublishingHouse.Services.Interfaces.Repositories;
using PublishingHouse.Tests.configuration;
using PublishingHouse.Tests.database;

namespace PublishingHouse.Tests;

public class RepositoryTestsBase
{
    protected const int UpdateTestId = 1;
    protected const int DeleteTestId = 2;
    protected SqlConnection? Connection;
    protected IUnitOfWork? UnitOfWork;

    [SetUp]
    public void Setup()
    {
        Connection = new SqlConnection(ConfigurationManager.ConnectionString);
        UnitOfWork = UnitOfWorkFactory.Create(Connection);
    }

    [TearDown]
    public void TearDown()
    {
        Connection?.Dispose();
        if (UnitOfWork is IDisposable disposable)
            disposable.Dispose();
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        DatabaseHelper.ClearDatabase();
        DatabaseHelper.SeedDatabase();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        DatabaseHelper.ClearDatabase();
    }
}
