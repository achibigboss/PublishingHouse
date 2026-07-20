using PublishingHouse.Repositories.UOF;
using Microsoft.Data.SqlClient;
using PublishingHouse.DTO;
using PublishingHouse.Tests;

namespace PublishingHouse.Tests;

public class AuthorRepositoryTest : RepositoryTestsBase
{
    [Test]
    public void InsertTest_ShouldInsertValidData()
    {
        var repository = UnitOfWork!.AuthorRepository;
        Author author = new Author
        {
            FirstName = "Author",
            LastName = "Four",
            GenderId = 1,
            IdNumber = "00000000004",
            BirthDay = new DateTime(1990, 1, 1),
            CityId = 1,
            CountryId = 1,
            PhoneNumber = "000000004",
            Email = "author3@mail.com",
            IsActive = true
        };

        int id = repository.Insert(author);
        var insertedAuthor = repository.GetById(id);
        Assert.That(insertedAuthor, Is.Not.Null);
        Assert.That(insertedAuthor.FirstName, Is.EqualTo(author.FirstName));
        Assert.That(insertedAuthor.LastName, Is.EqualTo(author.LastName));
        Assert.That(insertedAuthor.GenderId, Is.EqualTo(author.GenderId));
        Assert.That(insertedAuthor.IdNumber, Is.EqualTo(author.IdNumber));
        Assert.That(insertedAuthor.Email, Is.EqualTo(author.Email));
    }

    [Test]
    public void UpdateTest_ShouldUpdateValidData()
    {
        var repository = UnitOfWork!.AuthorRepository;
        var Author = repository.GetById(UpdateTestId);
        Author.IdNumber = "test0000002";
        Assert.DoesNotThrow(() => repository.Update(Author));
        var newAuthor = repository.GetById(UpdateTestId);
        Assert.That(newAuthor.AuthorId, Is.EqualTo(Author.AuthorId));
        Assert.That(newAuthor.IdNumber, Is.EqualTo(Author.IdNumber));
    }

    [Test]
    public void DeleteTest_ShouldDeleteValidData()
    {
        var repository = UnitOfWork!.AuthorRepository;
        var Author = repository.GetById(DeleteTestId);
        repository.Delete(Author.AuthorId);
        Assert.Throws<SqlException>(() =>  repository.GetById(DeleteTestId));   
    }

    [Test]
    public void InsertTest_ShouldNotInsertInvalidData()
    {
        var repository = UnitOfWork!.AuthorRepository;
        Author author = new Author
        {
            FirstName = "test",
            LastName = "test",
            GenderId = 999,
            IdNumber = "00000000005",
            BirthDay = new DateTime(1990, 1, 1),
            CityId = 1,
            CountryId = 1,
            PhoneNumber = "000000004",
            Email = "author3@mail.com",
            IsActive = true
        };

        Assert.Throws<SqlException>(() => repository.Insert(author));
    }

    [Test]
    public void UpdateTest_ShouldNotUpdateInvalidData()
    {
        var repository = UnitOfWork!.AuthorRepository;
        var author = repository.GetById(UpdateTestId);
        author.PhoneNumber = "123"; // 15 chars, exceeds char(11)
        Assert.Throws<SqlException>(() => repository.Update(author));
    }

    [Test]
    public void DeleteTest_ShouldNotDeleteValidData()
    {
        var repository = UnitOfWork!.AuthorRepository;
        Assert.Throws<SqlException>(() => repository.Delete(-1));
    }
}