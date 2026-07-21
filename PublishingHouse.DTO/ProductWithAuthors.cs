namespace PublishingHouse.DTO;

public class ProductWithAuthors : Product
{
    public List<Author> Authors { get; set; } = new();
}
