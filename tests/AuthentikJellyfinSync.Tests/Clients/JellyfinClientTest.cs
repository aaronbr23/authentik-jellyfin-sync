using AuthentikJellyfinSync.Clients;
using AuthentikJellyfinSync.Tests.Fakes;

namespace AuthentikJellyfinSync.Tests.Clients;

public class JellyfinClientTest
{
    [Fact]
    public async Task GetUserAsync_ReturnsOneUser()
    {
        FakeHttpMessageHandler handler = new FakeHttpMessageHandler();

        handler.ResponseBody = """
                               [{"Id": "abc", "Name": "aaron"}]
                               """;
        
        HttpClient http = new HttpClient(handler);

        http.BaseAddress = new Uri("http://jellyfin.test/");

        IJellyfinClient client = new JellyfinClient(http);

        IReadOnlyList<JellyfinUser> users = await client.GetUsersAsync();

        Assert.Single(users);

        Assert.Equal("aaron", users[0].Name);
    }
}