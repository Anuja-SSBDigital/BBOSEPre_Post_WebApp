using System;
using System.Collections.Generic;

namespace BbosePreJunDec2025_WebApp.EntityModels;

public partial class UserMst
{
    public int UserId { get; set; }

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Salt { get; set; } = null!;

    public string? PlainTextPassword { get; set; }

    public string? FullName { get; set; }

    public string? CollegeCode { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? LoggedAt { get; set; }

    public string? Ipaddress { get; set; }

    public string? UserAgent { get; set; }

    public string? CollegeName { get; set; }

    public int? FkRoleId { get; set; }
}
