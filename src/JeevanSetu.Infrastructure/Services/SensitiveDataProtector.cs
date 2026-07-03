using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using JeevanSetu.Application.Common;

namespace JeevanSetu.Infrastructure.Services
{
    public sealed class SensitiveDataProtector : ISensitiveDataProtector
    {
        public string Hash(string value)
        {
            var salt = new byte[128 / 8];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);

            var hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
                value,
                salt,
                KeyDerivationPrf.HMACSHA256,
                100_000,
                256 / 8));

            return hashed;
        }
    }
}
