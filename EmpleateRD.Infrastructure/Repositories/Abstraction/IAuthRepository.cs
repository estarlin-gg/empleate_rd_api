using EmpleateRD.Domain.Entities;

namespace EmpleateRD.Infrastructure.Repositories.Abstraction
{
    public interface IAuthRepository
    {
        Task<ApplicationUser> Register(string email, string password);
        Task<ApplicationUser> Login(string email, string password);
    }
}
