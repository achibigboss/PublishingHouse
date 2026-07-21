namespace PublishingHouse.DTO;

public class AuthorWithBooks : Author
{
    public List<Product> Books { get; set; } = new();
}