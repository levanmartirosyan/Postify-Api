using Postify_Api.Application.DTOs;
using Postify_Api.DTOs;
using Postify_Api.Models;

namespace Postify_Api.Application.Services.Auth
{
    public interface IAuthService
    {
        public Task<ServiceResponse<int>> Register(RegistrationDTO registerDTO);
        public Task<ServiceResponse<string>> Login(LoginDTO loginDTO);
        public Task<ServiceResponse<string>> SendVerificationCode(string email);
        public Task<ServiceResponse<string>> VerifyEmail(string email, string code);
        Task<ServiceResponse<string>> RecoverPassword(PasswordRecoveryDTO dto);

    }
}
