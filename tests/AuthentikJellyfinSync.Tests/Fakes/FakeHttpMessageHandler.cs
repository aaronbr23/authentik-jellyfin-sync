using System.Net;
using System.Text;

namespace AuthentikJellyfinSync.Tests.Fakes;

public class FakeHttpMessageHandler : HttpMessageHandler
{
    public string ResponseBody { get; set; } = "";

    public HttpRequestMessage? LastRequest { get; set; }
    
    public string? LastRequestBody { get; set; }
    
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        LastRequest = request;
        
        HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
        response.Content = new StringContent(ResponseBody, Encoding.UTF8, "application/json");

        if (request.Content != null)
        {
            LastRequestBody = await request.Content.ReadAsStringAsync(ct);
        }
            
        return response;   
    }
}