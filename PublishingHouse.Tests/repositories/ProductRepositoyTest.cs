using Microsoft.Data.SqlClient;
using PublishingHouse.DTO;

namespace PublishingHouse.Tests;

public class ProductRepositoyTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var repository = UnitOfWork!.ProductRepository;
        Product product = new Product
        {
            ProductName = "New Test Product",
            Annotation = new string('a', 101),
            ProductTypeId = 1,
            Isbn = "9999999999999",
            ReleaseDate = new DateTime(2020, 1, 1),
            PublisherId = 1,
            PageCount = 250,
            Address = "Test Address",
            IsActive = true
        };

        int id = repository.Insert(product);
        var insertedProduct = repository.GetById(id);

        Assert.That(insertedProduct, Is.Not.Null);
        Assert.That(insertedProduct.ProductName, Is.EqualTo(product.ProductName));
        Assert.That(insertedProduct.Isbn, Is.EqualTo(product.Isbn));
        Assert.That(insertedProduct.ProductTypeId, Is.EqualTo(product.ProductTypeId));
        Assert.That(insertedProduct.PublisherId, Is.EqualTo(product.PublisherId));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var repository = UnitOfWork!.ProductRepository;
        var product = repository.GetById(UpdateTestId);
        product.ProductName = "Updated Product Name";

        Assert.DoesNotThrow(() => repository.Update(product));

        var updatedProduct = repository.GetById(UpdateTestId);
        Assert.That(updatedProduct.ProductId, Is.EqualTo(product.ProductId));
        Assert.That(updatedProduct.ProductName, Is.EqualTo(product.ProductName));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        var repository = UnitOfWork!.ProductRepository;

        Assert.DoesNotThrow(() => repository.Delete(DeleteTestId));
        Assert.Throws<SqlException>(() => repository.GetById(DeleteTestId));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var repository = UnitOfWork!.ProductRepository;
        Product product = new Product
        {
            ProductName = "Invalid Product",
            Annotation = "too short",
            ProductTypeId = 1,
            Isbn = "9999999999998",
            ReleaseDate = new DateTime(2020, 1, 1),
            PublisherId = 1,
            PageCount = 250,
            Address = "Test Address",
            IsActive = true
        };

        Assert.Throws<SqlException>(() => repository.Insert(product));
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var repository = UnitOfWork!.ProductRepository;
        var product = repository.GetById(UpdateTestId);
        product.Annotation = "too short";

        Assert.Throws<SqlException>(() => repository.Update(product));
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        var repository = UnitOfWork!.ProductRepository;
        Assert.Throws<SqlException>(() => repository.Delete(-1));
    }
}
