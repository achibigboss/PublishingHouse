using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.Repositories;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class ProductTypeRepository : BaseRepository<ProductType>, IProductTypeRepository
{
    public ProductTypeRepository(IDbConnection connection, Func<IDbTransaction> getTransaction)
        : base(connection, getTransaction) { }

}
