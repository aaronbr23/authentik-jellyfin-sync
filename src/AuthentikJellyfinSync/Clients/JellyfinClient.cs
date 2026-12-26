using AuthentikJellyfinSync.Helpers;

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

    async Task<JellyfinUser> IJellyfinClient.CreateUserAsync(string name)
    {
        string password = PasswordGenerator.Generate();

        var body = new {Name = name, Password = password};
        JsonContent bodyContent = JsonContent.Create(body);

        HttpResponseMessage response = await http.PostAsync("Users/New", bodyContent);
        response.EnsureSuccessStatusCode();
        
        JellyfinUser? newUser = await response.Content.ReadFromJsonAsync<JellyfinUser>();

        if (newUser == null)
        {
            throw new Exception("Failed to create Jellyfin User");
        }
        
        return newUser;
    }
    
    async Task IJellyfinClient.DisableUserAsync(string id)
    {
        JellyfinUser? user = await http.GetFromJsonAsync<JellyfinUser>($"Users/{id}");

        if (user == null)
        {
            throw new Exception("No existing user with the given id found.");
        }

        user.Policy.IsDisabled = true;
        
        HttpResponseMessage response = await http.PostAsJsonAsync($"Users/{id}/Policy", user.Policy);
        
        response.EnsureSuccessStatusCode();
    }
    
    async Task IJellyfinClient.RenameUserAsync(string id, string newName)
    {
        JellyfinUser? user = await http.GetFromJsonAsync<JellyfinUser>($"Users/{id}");
        
        if (user == null)
        {
            throw new Exception("No existing user with the given id found.");
        }

        user.Name = newName;
        
        HttpResponseMessage response = await http.PostAsJsonAsync($"Users?userId={id}", user);
        response.EnsureSuccessStatusCode();
    }
    
    async Task IJellyfinClient.SetPasswordAsync(string id, string newPassword)
    {
        ArgumentException.ThrowIfNullOrEmpty(newPassword);
        
        object body = new { NewPw = newPassword };
        
        HttpResponseMessage response = await http.PostAsJsonAsync($"Users/Password?userId={id}", body);
        
        response.EnsureSuccessStatusCode();
    }

    async Task IJellyfinClient.EnableUserAsync(string id)
    {
        JellyfinUser? user = await http.GetFromJsonAsync<JellyfinUser>($"Users/{id}");

        if (user == null)
        {
            throw new Exception("No existing user with the given id found");
        }
        
        user.Policy.IsDisabled = false;
        
        HttpResponseMessage response = await http.PostAsJsonAsync($"Users/{id}/Policy", user.Policy); 
        
        response.EnsureSuccessStatusCode();
    }
}