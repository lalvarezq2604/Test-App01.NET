using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace App01.Application.Helper;

public static class EncrypHelper
{
    public static string GetEncryp(string texto)
    {
        byte[] salt = new byte[512 / 8];
        string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
        password: texto,
        salt: salt,
        prf: KeyDerivationPrf.HMACSHA256,
        iterationCount: 100000,
        numBytesRequested: 1024 / 8));
        return hashed;
    }
}
