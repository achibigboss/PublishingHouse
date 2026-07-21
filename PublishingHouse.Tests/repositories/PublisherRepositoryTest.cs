using Microsoft.Data.SqlClient;
using PublishingHouse.DTO;

namespace PublishingHouse.Tests;

public class PublisherRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var repository = UnitOfWork!.PublisherRepository;
        var publisher = new Publisher
        {
            Name = "test"
        };

        int id = repository.Insert(publisher);
        var insertedPublisher = repository.GetById(id);

        Assert.That(insertedPublisher, Is.Not.Null);
        Assert.That(insertedPublisher.PublisherId, Is.EqualTo(id));
        Assert.That(insertedPublisher.Name, Is.EqualTo("test"));
        Assert.That(insertedPublisher.IsActive, Is.True);
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var repository = UnitOfWork!.PublisherRepository;
        var publisher = repository.GetById(UpdateTestId);
        publisher.Name = "test1";

        Assert.DoesNotThrow(() => repository.Update(publisher));

        var updatedPublisher = repository.GetById(UpdateTestId);
        Assert.That(updatedPublisher.PublisherId, Is.EqualTo(publisher.PublisherId));
        Assert.That(updatedPublisher.Name, Is.EqualTo(publisher.Name));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        var repository = UnitOfWork!.PublisherRepository;

        Assert.DoesNotThrow(() => repository.Delete(DeleteTestId));
        Assert.Throws<SqlException>(() => repository.GetById(DeleteTestId));
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var repository = UnitOfWork!.PublisherRepository;
        var publisher = new Publisher
        {
            Name = null!
        };

        Assert.Throws<SqlException>(() => repository.Insert(publisher));
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var repository = UnitOfWork!.PublisherRepository;
        var publisher = repository.GetById(UpdateTestId);
        publisher.PublisherId = -1;

        Assert.Throws<SqlException>(() => repository.Update(publisher));
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        var repository = UnitOfWork!.PublisherRepository;
        Assert.Throws<SqlException>(() => repository.Delete(-1));
    }
}
