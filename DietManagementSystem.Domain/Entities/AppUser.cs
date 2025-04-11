using Microsoft.AspNetCore.Identity;

namespace DietManagementSystem.Domain.Entities;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = null!;
    public string? ProfileImageUrl { get; set; }
    public Dietitian? DietitianProfile { get; set; }
    public Client? ClientProfile { get; set; }
}