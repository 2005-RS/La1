using HackerRank1.Domain.Models;

namespace HackerRank1.Application.Abstractions.Security;

public interface ITokenGenerator
{
    string GenerateToken(User user);
}
