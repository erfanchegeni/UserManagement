using System.ComponentModel.DataAnnotations;

namespace UserManagement.WebUI.Models;

public class UserDto
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? PlaceOfBirth { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
}

public class CreateUserDto
{
    [Required(ErrorMessage = "نام کامل الزامی است")]
    [MaxLength(100, ErrorMessage = "نام کامل نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد")]
    [MinLength(2, ErrorMessage = "نام کامل باید حداقل ۲ کاراکتر باشد")]
    public string? FullName { get; set; }
    [Required(ErrorMessage = "تاریخ تولد الزامی است")]
    public DateTime? DateOfBirth { get; set; }
    [Required(ErrorMessage = "محل تولد الزامی است")]
    public string? PlaceOfBirth { get; set; }
    [Required(ErrorMessage = "ایمیل  الزامی است")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل صحیح نیست")]
    public string? Email { get; set; }
    [Required(ErrorMessage = "شماره تماس الزامی است")]
    public string? PhoneNumber { get; set; }
    [Required(ErrorMessage = "آدرس الزامی است")]
    public string? Address { get; set; }
}

public class UpdateUserDto
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? PlaceOfBirth { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
}

