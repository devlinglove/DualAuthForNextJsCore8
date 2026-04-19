using DualAuthForNextJs.Entities;

namespace DualAuthForNextJs.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}