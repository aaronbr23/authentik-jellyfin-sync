using System.ComponentModel.DataAnnotations;

namespace AuthentikJellyfinSync.Config;

public sealed class AuthentikOptions
{
    public const string SectionName = "Authentik";
    
    [Required, Url]
    public string BaseUrl { get; set; } = "";
    
    [Required]
    public string Token { get; set; } = "";
}