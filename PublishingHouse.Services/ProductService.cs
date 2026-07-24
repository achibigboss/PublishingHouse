using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.Repositories;
using PublishingHouse.Services.Interfaces.services;

namespace PublishingHouse.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public int Create(Product entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Validate(entity);

        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        try
        {
            var ProductId = _unitOfWork.ProductRepository.Insert(entity);
            _unitOfWork.Commit();
            return ProductId;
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

    public void Archive(int productId)
    {
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        try
        {
            _unitOfWork.ProductRepository.Delete(productId);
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

    public void Publish(int productId)
    {
        _unitOfWork.OpenConnection();
        _unitOfWork.BeginTransaction();
        try
        {
            _unitOfWork.ProductRepository.Publish(productId);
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

    public ProductWithAuthors GetByIdWithAuthors(int productId)
    {
        _unitOfWork.OpenConnection();
        try
        {
            return _unitOfWork.ProductRepository.GetByIdWithAuthors(productId);
        }
        finally
        {
            _unitOfWork.CloseConnection();
        }
    }

    private static void Validate(Product entity)
    {
        if (string.IsNullOrWhiteSpace(entity.ProductName) ||
            entity.ProductName.Length < 2 || entity.ProductName.Length > 250)
            throw new ArgumentException("Product name must be between 2 and 250 characters.");

        if (string.IsNullOrWhiteSpace(entity.Annotation) ||
            entity.Annotation.Length < 100 || entity.Annotation.Length > 500)
            throw new ArgumentException("Annotation must be between 100 and 500 characters.");

        if (string.IsNullOrWhiteSpace(entity.Isbn) ||
            entity.Isbn.Length != 13)
            throw new ArgumentException("ISBN must be exactly 13 digits.");
    }
}
