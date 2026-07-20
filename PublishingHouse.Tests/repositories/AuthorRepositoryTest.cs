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
}