namespace PublishingHouse.DTO;

public class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Annotation { get; set; } = null!;
    public int ProductTypeId { get; set; }
    public string Isbn { get; set; } = null!;
    public DateTime ReleaseDate { get; set; }
    public int PublisherId { get; set; }
    public int PageCount { get; set; }
    public string Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}