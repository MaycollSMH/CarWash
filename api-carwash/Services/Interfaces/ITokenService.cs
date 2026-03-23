using CarWash.Api.Models;

namespace CarWash.Api.Services.Interfaces;

public interface ITokenService
{
    string CreateToken(User user);
}
