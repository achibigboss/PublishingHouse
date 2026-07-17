namespace PublishingHouse.DTO;

public class Country
{
    public int CountryId { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}