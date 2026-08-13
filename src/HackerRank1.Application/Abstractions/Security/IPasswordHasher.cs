namespace HackerRank1.Application.Abstractions.Security;

public interface IPasswordHasher
{
    string Hash(string password, out string salt);

    bool Verify(string password, string storedHash, string storedSalt);
}
