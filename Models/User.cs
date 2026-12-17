using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GDTasarim.Web.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Phone { get; set; }

    public string? City { get; set; }

    public string? UserRole { get; set; }

    public DateTime? CreatedAt { get; set; }

    [NotMapped]
    public bool AktifMi { get; set; } = true;
}