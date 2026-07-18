namespace PublishingHouse.DTO;

public class Publisher
{
    public int PublisherId { get; set; }
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}