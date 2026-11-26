using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PetLimeira.Services
{
    public class Hasher
    {
        public static string GenHash(string senha)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(senha);
            byte[] hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }

        public static bool Verify(string senha, string hash) // Returns true if the senha value in SHA256 it's equal to the DB's hash and false for the opposite
        {
            return GenHash(senha) == hash;
        }
    }
}
