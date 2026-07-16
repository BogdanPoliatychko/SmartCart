using System.Security.Cryptography;

namespace ServerAPI.Services.Security
{
    public sealed class PasswordHasher
    {
        private const int SaltSize = 16; // salt size in bytes
        private const int HashSize = 32; // hash size in bytes
        private const int Iterations = 100000; // PBKDF2 iterations count

        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512; // hash algorithm

        // hash user password
        public string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

            // return hash and salt as hex strings
            return $"{Convert.ToHexString(hash)}-{Convert.ToHexString(salt)}";
        }

        public bool Verify(string password, string passwordHash)
        {
            string[] parts = passwordHash.Split('-');
            byte[] hash = Convert.FromHexString(parts[0]);
            byte[] salt = Convert.FromHexString(parts[1]);

            // generate hash from entered password using stored salt
            byte[] inputHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

            //return hash.SequenceEqual(inputHash);
            return CryptographicOperations.FixedTimeEquals(hash, inputHash);
        }
    }
}
