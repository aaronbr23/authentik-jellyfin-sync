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

    [Fact]
    public async Task GetUserByIdAsync_ReturnsUserAaron()
    {
        FakeHttpMessageHandler handler = new FakeHttpMessageHandler();

        handler.ResponseBody = """
                               {
                                   "Name": "aaron",
                                   "ServerId": "66e15435654c46522373823hdd723ebd",
                                   "Id": "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c",
                                   "PrimaryImageTag": "3408365412c1d5adba4905165bb04574",
                                   "HasPassword": true,
                                   "HasConfiguredPassword": true,
                                   "HasConfiguredEasyPassword": false,
                                   "EnableAutoLogin": false,
                                   "LastLoginDate": "2026-12-25T10:05:55.7560619Z",
                                   "LastActivityDate": "2026-12-27T21:54:24.5938927Z"
                               }
                               """;
        HttpClient http = new HttpClient(handler);

        http.BaseAddress = new Uri("http://jellyfin.test/");

        IJellyfinClient client = new JellyfinClient(http);

        string testId = "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c";

        JellyfinUser? user = await client.GetUserByIdAsync(testId);

        Assert.NotNull(user);
        
        Assert.Equal("aaron", user.Name);

        string requestUrl = handler.LastRequest!.RequestUri!.ToString();
        
        Assert.Equal(requestUrl, $"{http.BaseAddress}Users/{testId}");
    }

    [Fact]
    public async Task CreateUserAsync_CreateTestuser()
    {
        FakeHttpMessageHandler handler = new FakeHttpMessageHandler();

        handler.ResponseBody = """
                               {
                                   "Name": "Testuser",
                                   "ServerId": "66e15435654c416545615823hdd723ebd",
                                   "Id": "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c",
                                   "PrimaryImageTag": "3408365412c1d5adba4905165bb04574",
                                   "HasPassword": true,
                                   "HasConfiguredPassword": true,
                                   "HasConfiguredEasyPassword": false,
                                   "EnableAutoLogin": false,
                                   "LastLoginDate": "2026-12-25T10:05:55.7560619Z",
                                   "LastActivityDate": "2026-12-27T21:54:24.5938927Z"
                               }
                               """;
        HttpClient http = new HttpClient(handler);

        http.BaseAddress = new Uri("http://jellyfin.test/");

        IJellyfinClient client = new JellyfinClient(http);

       JellyfinUser user =  await client.CreateUserAsync("Testuser");
       
       Assert.NotNull(user);

       Assert.Equal("Testuser", user.Name);

       string requestUrl = handler.LastRequest!.RequestUri!.ToString();
       Assert.Equal($"{http.BaseAddress}Users/New", requestUrl);

       string requestBody = handler.LastRequestBody!;
       Assert.Contains("""
                       "name":"Testuser"
                       """, requestBody);
    }
    
    [Fact]
    public async Task SetPasswordAsync_SendsNewPassword()
    {
        FakeHttpMessageHandler handler = new FakeHttpMessageHandler();

        HttpClient http = new HttpClient(handler);

        http.BaseAddress = new Uri("http://jellyfin.test/");

        IJellyfinClient client = new JellyfinClient(http);

        await client.SetPasswordAsync("abc", "secret");

        string requestUrl = handler.LastRequest!.RequestUri!.ToString();
        Assert.Equal($"{http.BaseAddress}Users/Password?userId=abc", requestUrl);

        string requestBody = handler.LastRequestBody!;
        Assert.Contains("""
                        "newPw":"secret"
                        """, requestBody, StringComparison.OrdinalIgnoreCase);
    }
    
    [Fact]
    public async Task RenameUserAsync_SendsNewName()
    {
        FakeHttpMessageHandler handler = new FakeHttpMessageHandler();

        handler.ResponseBody = """
                               {"Id": "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c", "Name": "aaron"}
                               """;

        HttpClient http = new HttpClient(handler);

        http.BaseAddress = new Uri("http://jellyfin.test/");

        IJellyfinClient client = new JellyfinClient(http);

        string testId = "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c";

        await client.RenameUserAsync(testId, "Testuser");

        string requestUrl = handler.LastRequest!.RequestUri!.ToString();
        Assert.Equal($"{http.BaseAddress}Users?userId={testId}", requestUrl);

        string requestBody = handler.LastRequestBody!;
        Assert.Contains("""
                        "name":"Testuser"
                        """, requestBody, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DisableUserAsync_SendsIsDisabledTrue()
    {
        FakeHttpMessageHandler handler = new FakeHttpMessageHandler();

        handler.ResponseBody = """
                               {"Id": "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c", "Name": "aaron", "Policy": {"IsDisabled": false}}
                               """;

        HttpClient http = new HttpClient(handler);

        http.BaseAddress = new Uri("http://jellyfin.test/");

        IJellyfinClient client = new JellyfinClient(http);

        string testId = "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c";

        await client.DisableUserAsync(testId);

        string requestUrl = handler.LastRequest!.RequestUri!.ToString();
        Assert.Equal($"{http.BaseAddress}Users/{testId}/Policy", requestUrl);

        string requestBody = handler.LastRequestBody!;
        Assert.Contains("""
                        "isDisabled":true
                        """, requestBody, StringComparison.OrdinalIgnoreCase);
    }
    
    [Fact]
    public async Task EnableUserAsync_SendsIsDisabledFalse()
    {
        FakeHttpMessageHandler handler = new FakeHttpMessageHandler();

        handler.ResponseBody = """
                               {"Id": "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c", "Name": "aaron", "Policy": {"IsDisabled": true}}
                               """;

        HttpClient http = new HttpClient(handler);

        http.BaseAddress = new Uri("http://jellyfin.test/");

        IJellyfinClient client = new JellyfinClient(http);

        string testId = "563f76c7f3da4ad1b0dadshajldbsad7e279qwnjdd2c";

        await client.EnableUserAsync(testId);

        string requestUrl = handler.LastRequest!.RequestUri!.ToString();
        Assert.Equal($"{http.BaseAddress}Users/{testId}/Policy", requestUrl);

        string requestBody = handler.LastRequestBody!;
        Assert.Contains("""
                        "isDisabled":false
                        """, requestBody, StringComparison.OrdinalIgnoreCase);
    }
}