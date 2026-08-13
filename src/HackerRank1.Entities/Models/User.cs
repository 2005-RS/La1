using System.ComponentModel.DataAnnotations;

namespace HackerRank1.Entities.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string PasswordSalt { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}