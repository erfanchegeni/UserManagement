using System.Reflection;

namespace Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? PlaceOfBirth { get; set; }
    public string? Email { get; set; } 
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public bool IsDeleted { get; set; } = false;

}