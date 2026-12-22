namespace AuthentikJellyfinSync.Clients;

public class JellyfinClient(HttpClient http) :  IJellyfinClient
{
    Task<IReadOnlyList<JellyfinUser>> IJellyfinClient.GetUsersAsync()
    {
        throw new NotImplementedException();
    }

    Task<JellyfinUser?> IJellyfinClient.GetUserByIdAsync(string id)
    {
        throw new NotImplementedException();
    }

    Task<JellyfinUser> IJellyfinClient.CreateUserAsync(string name)
    {
        throw new NotImplementedException();
    }
    
    Task IJellyfinClient.DisableUserAsync(string id)
    {
        throw new NotImplementedException();
    }
    
    Task IJellyfinClient.RenameUserAsync(string id, string newName)
    {
        throw new NotImplementedException();
    }
    
    Task IJellyfinClient.SetPasswordAsync(string id, string newPassword)
    {
        throw new NotImplementedException();
    }

    Task IJellyfinClient.EnableUserAsync(string id)
    {
        throw new NotImplementedException();
    }
}