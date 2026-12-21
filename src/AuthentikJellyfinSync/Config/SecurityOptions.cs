using System.ComponentModel.DataAnnotations;

namespace AuthentikJellyfinSync.Config;

public sealed class SecurityOptions
{
    public const string SectionName = "Security";

    [Required]
    public string SharedSecret { get; set; } = "";
}