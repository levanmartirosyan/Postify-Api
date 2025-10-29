using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Postify_Api.Application.DTOs;
using Postify_Api.Application.Services.Auth;
using Postify_Api.Data;
using Postify_Api.Domain.Entities;
using Postify_Api.DTOs;
using Postify_Api.Models;
using Postify_Api.Services.Helpers;
using Postify_Api.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Postify_Api.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _email;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext dbContext, UserManager<User> userManager, IEmailService email, IConfiguration configuration)
        {
            _db = dbContext;
            _userManager = userManager;
            _email = email;
            _configuration = configuration;
        }

        public async Task<ServiceResponse<int>> Register(RegistrationDTO registerDTO)
        {
            var r = new ServiceResponse<int>();
            if (registerDTO is null) 
            { 
                r.IsSuccess = false; 
                r.ErrorMessage = "Invalid registration data."; 
                return r; 
            }

            var existing = await _userManager.FindByEmailAsync(registerDTO.Email);
            if (existing != null) 
            { 
                r.IsSuccess = false; 
                r.ErrorMessage = "Email is already in use."; 
                return r; 
            }

            var user = new User
            {
                Email = registerDTO.Email,
                UserName = registerDTO.Email,
                DisplayName = registerDTO.DisplayName,
                AvatarLink = registerDTO.AvatarLink,
                Role = "User"
            };

            var result = await _userManager.CreateAsync(user, registerDTO.Password);
            if (!result.Succeeded)
            {
                r.IsSuccess = false;
                r.ErrorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
                return r;
            }

            await IssueAndEmailCode(user.Email!);

            r.IsSuccess = true;
            r.Data = int.TryParse(user.Id, out var idInt) ? idInt : 0; 
            r.ErrorMessage = "Registered. Verification code sent to email.";
            return r;
        }

        public async Task<ServiceResponse<string>> Login(LoginDTO loginDTO)
        {
            var r = new ServiceResponse<string>();
            if (loginDTO is null) { 
                r.IsSuccess = false; 
                r.ErrorMessage = "Invalid login data."; 
                return r; 
            }

            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user == null) 
            { r.IsSuccess = false; 
                r.ErrorMessage = "Invalid email or password."; 
                return r; 
            }

            if (!user.EmailConfirmed)
            {
                r.IsSuccess = false;
                r.ErrorMessage = "Email not confirmed. Please verify your email.";
                return r;
            }

            var valid = await _userManager.CheckPasswordAsync(user, loginDTO.Password);
            if (!valid) 
            { 
                r.IsSuccess = false; 
                r.ErrorMessage = "Invalid email or password."; 
                return r; 
            }

            var token = GenerateJwtToken(user);

            r.IsSuccess = true;
            r.Data = token;
            return r;
        }

        public async Task<ServiceResponse<string>> SendVerificationCode(string email)
        {
            var ok = await IssueAndEmailCode(email);
            return new ServiceResponse<string>
            {
                IsSuccess = ok,
                Data = ok ? "sent" : null,
                ErrorMessage = ok ? "Verification code sent." : "Failed to send verification code."
            };
        }

        public async Task<ServiceResponse<string>> VerifyEmail(string email, string code)
        {
            var r = new ServiceResponse<string>();
            var normalized = Normalize(email);
            var now = DateTime.UtcNow;
            var inputHash = OtpHelper.HashCode(code); 

            var record = await _db.EmailVerifications
                .Where(x => x.Email == normalized && !x.IsUsed && x.ExpiresAt > now)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();

            if (record is null) 
            { 
                r.IsSuccess = false; 
                r.ErrorMessage = "No active code or code expired."; 
                return r; 
            }
            if (!string.Equals(record.CodeHash, inputHash, StringComparison.Ordinal))
            { 
                r.IsSuccess = false; 
                r.ErrorMessage = "Invalid code."; 
                return r; 
            }

            record.IsUsed = true;
            await _db.SaveChangesAsync();

            var user = await _userManager.FindByEmailAsync(normalized);
            if (user == null) 
            { 
                r.IsSuccess = false; 
                r.ErrorMessage = "User not found."; 
                return r; 
            }

            if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                await _userManager.UpdateAsync(user);
            }

            r.IsSuccess = true; r.ErrorMessage = "Email confirmed.";
            return r;
        }

        public async Task<ServiceResponse<string>> RecoverPassword(PasswordRecoveryDTO dto)
        {
            var resp = new ServiceResponse<string>();

            if (dto is null || string.IsNullOrWhiteSpace(dto.Email)
                || string.IsNullOrWhiteSpace(dto.Password) || string.IsNullOrWhiteSpace(dto.RepeatPassword))
            {
                resp.IsSuccess = false;
                resp.ErrorMessage = "Email and passwords are required.";
                return resp;
            }

            if (dto.Password != dto.RepeatPassword)
            {
                resp.IsSuccess = false;
                resp.ErrorMessage = "Passwords do not match.";
                return resp;
            }

            var user = await _userManager.FindByEmailAsync(dto.Email.Trim());
            if (user is null)
            {
                resp.IsSuccess = false;
                resp.ErrorMessage = "Email is not registered.";
                return resp;
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, dto.Password);

            if (!result.Succeeded)
            {
                resp.IsSuccess = false;
                resp.ErrorMessage = string.Join("; ", result.Errors.Select(e => e.Description));
                return resp;
            }

            resp.IsSuccess = true;
            resp.Data = "Password has been reset.";
            return resp;
        }


        private async Task<bool> IssueAndEmailCode(string email)
        {
            var normalized = Normalize(email);

            var actives = await _db.EmailVerifications
                .Where(x => x.Email == normalized && !x.IsUsed && x.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();
            foreach (var a in actives) a.IsUsed = true;

            var code = OtpHelper.GenerateCode(6);     
            var hash = OtpHelper.HashCode(code);  
            var expires = DateTime.UtcNow.AddMinutes(10);

            _db.EmailVerifications.Add(new EmailVerification
            {
                Email = normalized,
                CodeHash = hash,
                ExpiresAt = expires,
                IsUsed = false
            });
            await _db.SaveChangesAsync();

            var body = $@"
            <div style=""font-family:Segoe UI,Arial,sans-serif;max-width:520px"">
              <h3>Your verification code</h3>
              <div style=""font-size:26px;font-weight:700;letter-spacing:4px;margin:12px 0"">{WebUtility.HtmlEncode(code)}</div>
              <p>This code expires at <b>{expires:u}</b> (UTC).</p>
            </div>";

            var send = await _email.SendEmail(normalized, "Your verification code", body);
            return send.IsSuccess;
        }

        private static string Normalize(string email) => email.Trim().ToLowerInvariant();

        private string GenerateJwtToken(User user)
        {
            var now = DateTime.UtcNow;

            var claims = new List<Claim>

            {
               new Claim(JwtRegisteredClaimNames.Sub, user.Id),
               new Claim(ClaimTypes.NameIdentifier, user.Id),
               new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
               new Claim(ClaimTypes.Name, user.DisplayName ?? ""),
               new Claim(ClaimTypes.Role, user.Role ?? "User"),
               new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                notBefore: now,
                expires: now.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
