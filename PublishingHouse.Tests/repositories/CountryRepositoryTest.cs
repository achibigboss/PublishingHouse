using Microsoft.Data.SqlClient;
using PublishingHouse.DTO;

namespace PublishingHouse.Tests;

public class CountryRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var repository = UnitOfWork!.CountryRepository;
        var country = new Country
        {
            Name = "test"
        };
        int id = repository.Insert(country);
        var newcountry = repository.GetById(id);
        Assert.IsNotNull(newcountry);
        Assert.That(newcountry.CountryId, Is.EqualTo(id));
        Assert.That(newcountry.Name, Is.EqualTo("test"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var repository = UnitOfWork!.CountryRepository;
        var country = repository.GetById(UpdateTestId);
        country.Name = "test1";
        Assert.DoesNotThrow(() => repository.Update(country));
        var newcountry = repository.GetById(UpdateTestId);
        Assert.That(newcountry.CountryId, Is.EqualTo(country.CountryId));
        Assert.That(newcountry.Name, Is.EqualTo(country.Name));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        var repository = UnitOfWork!.CountryRepository;
        repository.Delete(DeleteTestId);
        Assert.Throws<SqlException>(() => repository.GetById(DeleteTestId));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var repository = UnitOfWork!.CountryRepository;
        var country = new Country
        {
            Name = null
        };
        Assert.Throws<SqlException>(() => repository.Insert(country));
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var repository = UnitOfWork!.CountryRepository;
        var country = repository.GetById(UpdateTestId);
        country.CountryId = -1;
        Assert.Throws<SqlException>(() => repository.Update(country));
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        var repository = UnitOfWork!.CountryRepository;
        Assert.Throws<SqlException>(() => repository.Delete(-1));
    }
}