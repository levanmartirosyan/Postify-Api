using Postify_Api.Models;

namespace Postify_Api.Services.Interfaces
{
    public interface IEmailService
    {
        Task<ServiceResponse<bool>> SendEmail(string toEmail, string subject, string verificationCode);
    }
}
