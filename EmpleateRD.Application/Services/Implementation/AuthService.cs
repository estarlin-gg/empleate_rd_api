using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EmpleateRD.Application.Dtos.Auth;
using EmpleateRD.Application.Services.Abstraction;
using EmpleateRD.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EmpleateRD.Application.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }
        public async Task<AuthResponse> Login(LoginDto credentials)
        {
            var user = await _userManager.FindByEmailAsync(credentials.Email)
                 ?? throw new InvalidOperationException("INVALID_CREDENTIALS");
            var res = await _signInManager
                .CheckPasswordSignInAsync(user, credentials.Password, false);

            if (!res.Succeeded)
                throw new InvalidOperationException("INVALID_CREDENTIALS");

            var token = GenerateToken(user);
            var data = new AuthResponse
            {
                Email = credentials.Email,
                Token = token
            };
            return data;
        }

        public async Task<AuthResponse> Register(RegisterDto credentials)
        {
            var isExist = await _userManager.FindByEmailAsync(credentials.Email);
            if (isExist != null)
                throw new InvalidOperationException("USER_ALREADY_EXISTS");


            if (!await _roleManager.RoleExistsAsync(credentials.Role))
                throw new InvalidOperationException("INVALID_ROLE");

            var user = new ApplicationUser
            {
                Email = credentials.Email,
                UserName = credentials.Email
            };


            var res = await _userManager.CreateAsync(user, credentials.Password);

            if (!res.Succeeded)
                throw new InvalidOperationException(
                    string.Join("|", res.Errors.Select(e => e.Code))
                );

            await _userManager.AddToRoleAsync(user, credentials.Role);

        
            var token =  GenerateToken(user);

            return new AuthResponse
            {
                Email = user.Email!,
                Token = token
            };
        }

        private string GenerateToken(ApplicationUser user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("userId", user.Id),
                new Claim("email", user.Email),
                new Claim("username", user.UserName),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                 new Claim(ClaimTypes.NameIdentifier, user.Id),
            };

            var token = new JwtSecurityToken(

                claims: claims,
                expires: DateTime.UtcNow.AddMonths(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
