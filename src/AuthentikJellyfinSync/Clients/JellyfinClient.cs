namespace AuthentikJellyfinSync.Clients;

public class JellyfinClient(HttpClient http) :  IJellyfinClient
{
    async Task<IReadOnlyList<JellyfinUser>> IJellyfinClient.GetUsersAsync()
    {
        List<JellyfinUser>? users = await http.GetFromJsonAsync<List<JellyfinUser>>("Users");
        return users ?? [];
    }

    async Task<JellyfinUser?> IJellyfinClient.GetUserByIdAsync(string id)
    {
        JellyfinUser? user = await http.GetFromJsonAsync<JellyfinUser>($"Users/{id}");
        return user ?? null;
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