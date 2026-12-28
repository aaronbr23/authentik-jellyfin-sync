namespace AuthentikJellyfinSync.Clients;

public interface IJellyfinClient
{
    Task<IReadOnlyList<JellyfinUser>> GetUsersAsync();
    
    Task<JellyfinUser?> GetUserByIdAsync(string id);
    
    Task<JellyfinUser> CreateUserAsync(string name);
    
    Task SetPasswordAsync(string id, string password);

    Task RenameUserAsync(string id, string name);

    Task DisableUserAsync(string id);
    
    Task EnableUserAsync(string id);
}