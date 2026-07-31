using AuthenticationAPI.DTO;

namespace AuthenticationAPI.Interfaces;

public interface IUserService
{
    Task<List<UserDto>> GetAllUsers();
    Task<UserDto?> GetUserById(string id);
    Task<bool>DeleteAsync(string id);
    Task<bool> AssignRoleAsync(string id, string role);
}