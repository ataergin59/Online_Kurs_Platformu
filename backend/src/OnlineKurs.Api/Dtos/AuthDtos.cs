using System.ComponentModel.DataAnnotations;

namespace OnlineKurs.Api.Dtos;

/// <summary>Kayıt isteği. Şifre BCrypt ile hash'lenerek saklanır.</summary>
public class RegisterRequest
{
    /// <example>Deniz Arslan</example>
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Ad soyad 3-100 karakter olmalıdır.")]
    public string FullName { get; set; } = string.Empty;

    /// <example>deniz@ornek.com</example>
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    /// <example>Sifre1234</example>
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = "Şifre 8-64 karakter olmalıdır.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Şifre en az bir harf ve bir rakam içermelidir.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>"Student" veya "Instructor". Admin hesabı kayıt ile oluşturulamaz.</summary>
    /// <example>Student</example>
    [Required]
    [RegularExpression("^(Student|Instructor)$", ErrorMessage = "Rol 'Student' veya 'Instructor' olmalıdır.")]
    public string Role { get; set; } = "Student";
}

public class LoginRequest
{
    /// <example>ayse@onlinekurs.com</example>
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = string.Empty;

    /// <example>Demo1234!</example>
    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Password { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    /// <example>Sifre1234</example>
    [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
    public string CurrentPassword { get; set; } = string.Empty;

    /// <example>YeniSifre1234</example>
    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = "Şifre 8-64 karakter olmalıdır.")]
    [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "Şifre en az bir harf ve bir rakam içermelidir.")]
    public string NewPassword { get; set; } = string.Empty;
}

public record UserDto(int Id, string FullName, string Email, string Role, int? InstructorId);

public record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);
