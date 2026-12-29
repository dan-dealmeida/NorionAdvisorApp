using System;
using System.Linq;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using NorionAdvisor.Utilities;

namespace NorionAdvisor.Pages
{
    public class ResetPasswordModel : PageModel
    {
        [BindProperty]
        public ResetPasswordInputModel Input { get; set; }

        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }

        private readonly string _connectionString;

        public ResetPasswordModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet()
        {
            if (!IsRecoveryVerified())
            {
                return RedirectToPage("/ForgotPassword");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!IsRecoveryVerified())
            {
                return RedirectToPage("/ForgotPassword");
            }

            if (Input == null || string.IsNullOrEmpty(Input.NewPassword) || string.IsNullOrEmpty(Input.ConfirmPassword))
            {
                ErrorMessage = "Por favor, preencha todos os campos.";
                return Page();
            }

            if (Input.NewPassword != Input.ConfirmPassword)
            {
                ErrorMessage = "As senhas não coincidem. Por favor, tente novamente.";
                return Page();
            }

            if (!IsPasswordSafe(Input.NewPassword))
            {
                ErrorMessage = "A senha não atende aos critérios de segurança. Certifique-se de que ela tenha pelo menos 8 caracteres, uma letra maiúscula, uma minúscula e um número.";
                return Page();
            }

            try
            {
                var savedEmail = HttpContext.Session.GetString("RecoveryEmail");
                if (string.IsNullOrEmpty(savedEmail))
                {
                    return RedirectToPage("/ForgotPassword");
                }

                string hashedPassword = PasswordHasher.HashPassword(Input.NewPassword);

                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    string query = "UPDATE Usuario SET SenhaCalculadora = @NewPassword WHERE Email = @Email";
                    int rowsAffected = dbConnection.Execute(query, new { NewPassword = hashedPassword, Email = savedEmail });

                    if (rowsAffected > 0)
                    {
                        HttpContext.Session.Remove("RecoveryCode");
                        HttpContext.Session.Remove("RecoveryEmail");
                        HttpContext.Session.Remove("RecoveryCodeExpiresAtUtc");
                        HttpContext.Session.Remove("RecoveryAttempts");
                        HttpContext.Session.Remove("RecoveryCodeVerified");

                        SuccessMessage = "Senha redefinida com sucesso!";
                        return RedirectToPage("/Login");
                    }
                    else
                    {
                        ErrorMessage = "Erro ao redefinir a senha. Por favor, tente novamente.";
                        return Page();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao redefinir senha: {ex.Message}");
                ErrorMessage = "Ocorreu um erro. Por favor, tente novamente.";
                return Page();
            }
        }

        private bool IsRecoveryVerified()
        {
            return string.Equals(HttpContext.Session.GetString("RecoveryCodeVerified"), "true", StringComparison.Ordinal) &&
                   !string.IsNullOrEmpty(HttpContext.Session.GetString("RecoveryEmail"));
        }

        private bool IsPasswordSafe(string password)
        {
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit);
        }
    }

    public class ResetPasswordInputModel
    {
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
