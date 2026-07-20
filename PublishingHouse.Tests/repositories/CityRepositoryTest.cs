using Microsoft.Data.SqlClient;
using PublishingHouse.DTO;

namespace PublishingHouse.Tests;

public class CityRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var repository = UnitOfWork!.CityRepository;
        City city = new City
        {
            Name = "test",
            CountryId = 1
        };
        int id = repository.Insert(city);
        var newcity = repository.GetById(id);
        Assert.IsNotNull(newcity);
        Assert.That(city.Name, Is.EqualTo(newcity.Name));
        Assert.That(city.CountryId, Is.EqualTo(newcity.CountryId));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var repository = UnitOfWork!.CityRepository;
        var city = repository.GetById(UpdateTestId);
        city.Name = "updatedcity";
        Assert.DoesNotThrow(() => repository.Update(city));
        var newcity = repository.GetById(UpdateTestId);
        Assert.That(city.Name, Is.EqualTo(newcity.Name));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        var repository = UnitOfWork!.CityRepository;
        repository.Delete(DeleteTestId);
        Assert.Throws<SqlException>(() =>  repository.GetById(DeleteTestId));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var repository = UnitOfWork!.CityRepository;
        City city = new City
        {
            Name = "test",
            CountryId = -1
        };
        Assert.Throws<SqlException>(() => repository.Insert(city));
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var repository = UnitOfWork!.CityRepository;
        var city = repository.GetById(UpdateTestId);
        city.CityId = -1;
        Assert.Throws<SqlException>(() => repository.Update(city));
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        var repository = UnitOfWork!.CityRepository;
        Assert.Throws<SqlException>(() => repository.Delete(-1));
    }
}