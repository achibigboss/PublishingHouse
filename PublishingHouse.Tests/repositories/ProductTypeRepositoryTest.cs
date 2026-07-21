using Microsoft.Data.SqlClient;
using PublishingHouse.DTO;

namespace PublishingHouse.Tests;

public class ProductTypeRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var repository = UnitOfWork!.ProductTypeRepository;
        var productType = new ProductType
        {
            Name = "test"
        };

        int id = repository.Insert(productType);
        var insertedProductType = repository.GetById(id);

        Assert.That(insertedProductType, Is.Not.Null);
        Assert.That(insertedProductType.ProductTypeId, Is.EqualTo(id));
        Assert.That(insertedProductType.Name, Is.EqualTo("test"));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var repository = UnitOfWork!.ProductTypeRepository;
        var productType = repository.GetById(UpdateTestId);
        productType.Name = "test1";

        Assert.DoesNotThrow(() => repository.Update(productType));

        var updatedProductType = repository.GetById(UpdateTestId);
        Assert.That(updatedProductType.ProductTypeId, Is.EqualTo(productType.ProductTypeId));
        Assert.That(updatedProductType.Name, Is.EqualTo(productType.Name));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        var repository = UnitOfWork!.ProductTypeRepository;

        Assert.DoesNotThrow(() => repository.Delete(DeleteTestId));
        Assert.Throws<SqlException>(() => repository.GetById(DeleteTestId));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var repository = UnitOfWork!.ProductTypeRepository;
        var productType = new ProductType
        {
            Name = null!
        };

        Assert.Throws<SqlException>(() => repository.Insert(productType));
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var repository = UnitOfWork!.ProductTypeRepository;
        var productType = repository.GetById(UpdateTestId);
        productType.ProductTypeId = -1;

        Assert.Throws<SqlException>(() => repository.Update(productType));
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        var repository = UnitOfWork!.ProductTypeRepository;
        Assert.Throws<SqlException>(() => repository.Delete(-1));
    }
}
