using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

public class User
{
    public long Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [Range(18, 120)]
    public int Age { get; set; }
}

public class UserDTO
{
    public long Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    [Required]
    [Range(18, 120)]
    public int Age { get; set; }
}