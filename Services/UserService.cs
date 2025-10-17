using Shaunebu.MAUI.StateManager.Client.Models;

namespace Shaunebu.MAUI.StateManager.Client.Services;

public interface IUserService
{
    Task<List<User>> GetUsersAsync();
    Task<List<User>> GetEmptyUsersAsync();
    Task<List<User>> GetUsersWithErrorAsync();
}

public class UserService : IUserService
{
    public async Task<List<User>> GetUsersAsync()
    {
        await Task.Delay(2000);

        return new List<User>
        {
            new User { Name = "Juan Pérez", Email = "juan@email.com", Avatar = "👨" },
            new User { Name = "María García", Email = "maria@email.com", Avatar = "👩" },
            new User { Name = "Carlos López", Email = "carlos@email.com", Avatar = "🧔" },
            new User { Name = "Ana Martínez", Email = "ana@email.com", Avatar = "👩‍💼" },
            new User { Name = "Pedro Rodríguez", Email = "pedro@email.com", Avatar = "👨‍💼" }
        };
    }

    public async Task<List<User>> GetEmptyUsersAsync()
    {
        await Task.Delay(1500);
        return new List<User>();
    }

    public async Task<List<User>> GetUsersWithErrorAsync()
    {
        await Task.Delay(1000);
        throw new Exception("Error de conexión: No se pudo conectar al servidor. Verifica tu conexión a internet.");
    }
}