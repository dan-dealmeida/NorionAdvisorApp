using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NorionAdvisor.Models;

namespace NorionAdvisor.Pages
{
    public class VerifyCodeModel : PageModel
    {
        private const int MaxVerificationAttempts = 5;

        [BindProperty]
        public VerifyCodeInputModel Input { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (Input == null || string.IsNullOrWhiteSpace(Input.Code))
            {
                ErrorMessage = "Por favor, insira o código de recuperação.";
                return Page();
            }

            try
            {
                var savedCode = HttpContext.Session.GetString("RecoveryCode");
                var savedEmail = HttpContext.Session.GetString("RecoveryEmail");
                var expiresAtRaw = HttpContext.Session.GetString("RecoveryCodeExpiresAtUtc");
                int attempts = HttpContext.Session.GetInt32("RecoveryAttempts") ?? 0;

                if (string.IsNullOrEmpty(savedCode) ||
                    string.IsNullOrEmpty(savedEmail) ||
                    string.IsNullOrEmpty(expiresAtRaw) ||
                    !DateTime.TryParse(expiresAtRaw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime expiresAtUtc))
                {
                    ErrorMessage = "Código incorreto ou expirado. Por favor, tente novamente.";
                    return Page();
                }

                if (DateTime.UtcNow > expiresAtUtc)
                {
                    ClearRecoverySession();
                    ErrorMessage = "Código expirado. Por favor, solicite um novo código.";
                    return RedirectToPage("/ForgotPassword");
                }

                if (attempts >= MaxVerificationAttempts)
                {
                    ClearRecoverySession();
                    ErrorMessage = "Número máximo de tentativas excedido. Por favor, solicite um novo código.";
                    return RedirectToPage("/ForgotPassword");
                }

                byte[] submittedBytes = Encoding.UTF8.GetBytes(Input.Code.Trim());
                byte[] expectedBytes = Encoding.UTF8.GetBytes(savedCode);

                bool isMatch = submittedBytes.Length == expectedBytes.Length &&
                               CryptographicOperations.FixedTimeEquals(submittedBytes, expectedBytes);

                if (isMatch)
                {
                    HttpContext.Session.SetString("RecoveryCodeVerified", "true");
                    HttpContext.Session.Remove("RecoveryCode");
                    HttpContext.Session.Remove("RecoveryCodeExpiresAtUtc");
                    HttpContext.Session.Remove("RecoveryAttempts");
                    return RedirectToPage("/ResetPasswordModel");
                }

                attempts++;
                HttpContext.Session.SetInt32("RecoveryAttempts", attempts);

                if (attempts >= MaxVerificationAttempts)
                {
                    ClearRecoverySession();
                    return RedirectToPage("/ForgotPassword");
                }

                ErrorMessage = "Código incorreto. Por favor, tente novamente.";
                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro na verificação de código: {ex.Message}");
                ErrorMessage = "Ocorreu um erro. Por favor, tente novamente.";
                return Page();
            }
        }

        private void ClearRecoverySession()
        {
            HttpContext.Session.Remove("RecoveryCode");
            HttpContext.Session.Remove("RecoveryEmail");
            HttpContext.Session.Remove("RecoveryCodeExpiresAtUtc");
            HttpContext.Session.Remove("RecoveryAttempts");
            HttpContext.Session.Remove("RecoveryCodeVerified");
        }
    }
}
