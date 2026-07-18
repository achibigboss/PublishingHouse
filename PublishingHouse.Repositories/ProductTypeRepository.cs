using PublishingHouse.DTO;
using System.Data;

namespace PublishingHouse.Repositories;

internal sealed class ProductTypeRepository : BaseRepository<ProductType>
{
    public ProductTypeRepository(IDbConnection connection) 
        : base(connection) { }
    
}
