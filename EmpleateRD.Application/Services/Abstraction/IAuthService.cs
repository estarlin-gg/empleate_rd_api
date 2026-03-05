using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmpleateRD.Application.Dtos.Auth;

namespace EmpleateRD.Application.Services.Abstraction
{
    public interface IAuthService
    {
        Task<AuthResponse> Register(RegisterDto credentials);
        Task<AuthResponse> Login(LoginDto credentials);
    }
}
