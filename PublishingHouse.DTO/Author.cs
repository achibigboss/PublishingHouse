namespace PublishingHouse.DTO;

public class Author
{
    public int AuthorId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public int GenderId { get; set; }
    public string IdNumber { get; set; } = null!;
    public DateTime BirthDay { get; set; }
    public int Cityid { get; set; }
    public int CountryId { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public bool IsActive { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime UpdateDate { get; set; }
}