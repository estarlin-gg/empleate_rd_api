using EmpleateRD.Domain.Entities;
using EmpleateRD.Infrastructure.Repositories.Abstraction;
using Microsoft.AspNetCore.Identity;

namespace EmpleateRD.Infrastructure.Repositories.Implementation
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthRepository(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public async Task<ApplicationUser> Login(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email)
                 ?? throw new InvalidOperationException("INVALID_CREDENTIALS");
            var res = await _signInManager
                .CheckPasswordSignInAsync(user, password, false);

            if (!res.Succeeded)
                throw new InvalidOperationException("INVALID_CREDENTIALS");

            return user;
        }

        public async Task<ApplicationUser> Register(string email, string password)
        {
            var isExist = await _userManager.FindByEmailAsync(email);
            if (isExist != null)
            {
                throw new InvalidOperationException("USER_ALREADY_EXISTS");
            }
            var user = new ApplicationUser { Email = email, };

            var res = await _userManager.CreateAsync(user, password!);

            if (!res.Succeeded)
            {
                throw new InvalidOperationException(
                   string.Join("|", res.Errors.Select(e => e.Code))
               );
            }
            return user;
        }
    }
}
