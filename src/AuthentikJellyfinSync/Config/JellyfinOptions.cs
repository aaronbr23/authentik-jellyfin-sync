using System.ComponentModel.DataAnnotations;

namespace AuthentikJellyfinSync.Config;

public sealed class JellyfinOptions
{
    public const string SectionsName = "Jellyfin";
    
    [Required, Url]
    public string BaseUrl { get; set; } = "";
    
    [Required]
    public string ApiKey { get; set; } = "";
}