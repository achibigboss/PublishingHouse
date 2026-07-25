using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.services;
using PublishingHouse.Services.Interfaces.Repositories;

namespace PublishingHouse.Services;

public class AuthorService : IAuthorService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public Author GetById(int authorId)
    {
        _unitOfWork.OpenConnection();
        try
        {
            return _unitOfWork.AuthorRepository.GetById(authorId);
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    public void Delete(int authorId)
    {
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        try
        {
            _unitOfWork.AuthorRepository.Delete(authorId);
            _unitOfWork.Commit();
        }
        catch
        {
            _unitOfWork.Rollback();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    public void AddBook(int authorId, int productId)
    {
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        try
        {
            _unitOfWork.AuthorRepository.AddBook(authorId, productId);
            _unitOfWork.Commit();
        }
        catch
        {
            _unitOfWork.Rollback();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    public void RemoveBook(int authorId, int productId)
    {
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        try
        {
            _unitOfWork.AuthorRepository.RemoveBook(authorId, productId);
            _unitOfWork.Commit();
        }
        catch
        {
            _unitOfWork.Rollback();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    public AuthorWithBooks GetByIdWithBooks(int authorId)
    {
        _unitOfWork.OpenConnection();
        try
        {
            return _unitOfWork.AuthorRepository.GetByIdWithBooks(authorId);
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    public void Update(Author entity)
    {
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        try
        {
            ArgumentNullException.ThrowIfNull(entity);
            Validate(entity);

            _unitOfWork.AuthorRepository.Update(entity);
            _unitOfWork.Commit();
        }
        catch
        {
            _unitOfWork.Rollback(); throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    public int Create(Author entity)
    {
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        try
        {
            ArgumentNullException.ThrowIfNull(entity);
            Validate(entity);

            var authorId = _unitOfWork.AuthorRepository.Insert(entity);
            _unitOfWork.Commit();
            return authorId;
        }
        catch
        {
            _unitOfWork.Rollback();
            throw;
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    private static void Validate(Author entity)
    {
        if (string.IsNullOrWhiteSpace(entity.FirstName) ||
            entity.FirstName.Length < 2 || entity.FirstName.Length > 50)
            throw new ArgumentException("Firstname name must be between 2 and 50 charecter");
        if (string.IsNullOrWhiteSpace(entity.LastName) ||
            entity.LastName.Length < 2 || entity.LastName.Length > 50)
            throw new ArgumentException("Lastname name must be between 2 and 50 charecter");
        if (string.IsNullOrWhiteSpace(entity.IdNumber) ||entity.IdNumber.Length != 11)
            throw new ArgumentException("Id number must be exactly 11 digits.");
        var minBirthDate = DateTime.Today.AddYears(-18);
        if (entity.BirthDay > minBirthDate)
            throw new ArgumentException("Author must be at least 18 years old.");
    }
}