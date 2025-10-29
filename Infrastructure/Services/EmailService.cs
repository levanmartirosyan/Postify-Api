using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Postify_Api.Models;
using Postify_Api.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Postify_Api.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<SmtpSettings> settings, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<ServiceResponse<bool>> SendEmail(
            string toEmail,
            string subject,
            string htmlBody)
        {
            var resp = new ServiceResponse<bool>();

            try
            {
                var normalized = NormalizeEmail(toEmail);
                if (!IsValidEmail(normalized))
                {
                    resp.IsSuccess = false;
                    resp.ErrorMessage = "Invalid recipient email.";
                    return resp;
                }

                using var client = new SmtpClient(_settings.Host, _settings.Port)
                {
                    Credentials = new NetworkCredential(_settings.User, _settings.Password),
                    EnableSsl = _settings.EnableSsl,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Timeout = 10000 
                };

                using var mail = new MailMessage
                {
                    From = new MailAddress(_settings.User, "Postify"),
                    Subject = subject,
                    Body = htmlBody,
                    IsBodyHtml = true
                };
                mail.To.Add(normalized);

                await client.SendMailAsync(mail);

                resp.IsSuccess = true;
                resp.Data = true;
                return resp;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                resp.IsSuccess = false;
                resp.ErrorMessage = "Email sending failed.";
                return resp;
            }
        }

        public string BuildVerificationEmail(string code, DateTime expiresUtc)
        {
            var expires = expiresUtc.ToString("u"); 
            return $@"
                <div style=""font-family:Segoe UI,Arial,sans-serif;max-width:520px"">
                  <h2>Verify your email</h2>
                  <p>Use the code below to complete verification. It expires at <b>{expires}</b> (UTC).</p>
                  <div style=""font-size:28px;font-weight:700;letter-spacing:4px;margin:16px 0"">{WebUtility.HtmlEncode(code)}</div>
                  <p>If you didn't request this, you can ignore this email.</p>
                </div>";
        }

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private static bool IsValidEmail(string email)
        {
            try
            {
                _ = new MailAddress(email);
                return true;
            }
            catch { return false; }
        }

        private static string StripHtml(string html)
        {
            var noTags = Regex.Replace(html, "<.*?>", string.Empty);
            return WebUtility.HtmlDecode(noTags).Trim();
        }
    }
}
