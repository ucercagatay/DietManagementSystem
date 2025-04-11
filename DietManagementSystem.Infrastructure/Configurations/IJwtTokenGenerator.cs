namespace DietManagementSystem.Infrastructure.Configurations;

public interface IJwtTokenGenerator
{
    string GenerateToken(string userId, string email, IList<string> roles);
}