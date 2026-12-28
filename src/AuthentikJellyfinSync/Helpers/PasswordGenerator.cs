using System.Security.Cryptography;

namespace AuthentikJellyfinSync.Helpers;

public class PasswordGenerator
{
    private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

    public static string Generate(int lenght = 20)
    {
        return RandomNumberGenerator.GetString(Chars, lenght);
    }
}