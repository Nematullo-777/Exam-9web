using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Members;

public class UpdateMemberDto
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = null!;

    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = null!;
}
