using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

public class RegisterRequest
{
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad soyad 3-100 karakter olmalıdır.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = "Şifre 8-64 karakter olmalıdır.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Şifre en az bir harf ve bir rakam içermelidir.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>"Student" veya "Instructor". Admin hesabı kayıt ile oluşturulamaz.</summary>
    [Required]
    [RegularExpression("^(Student|Instructor)$", ErrorMessage = "Rol 'Student' veya 'Instructor' olmalıdır.")]
    public string Role { get; set; } = "Student";
}

public class LoginRequest
{
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Password { get; set; } = string.Empty;
}

public record UserDto(int Id, string FullName, string Email, string Role, int? InstructorId);

public record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);
