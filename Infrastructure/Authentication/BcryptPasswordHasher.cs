using Application.Interfaces;

namespace Infrastructure.Authentication
{
    public class BcryptPasswordHasher : IPasswordHasher
    {
        private const int WorkFactor = 12; //The WorkFactor means how many times the hashing algorithm loops internally to process a password.

        public string Hash(string password) =>
            BCrypt.Net.BCrypt.EnhancedHashPassword(password, WorkFactor);

        public bool Verify(string password, string hash) =>
            BCrypt.Net.BCrypt.EnhancedVerify(password, hash);
    }
}
