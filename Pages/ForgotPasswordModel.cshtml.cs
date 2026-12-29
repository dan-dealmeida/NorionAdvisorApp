using System;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using NorionAdvisor.Models;
using NorionAdvisor.Services;
using NorionAdvisor.Utilities;

namespace NorionAdvisor.Pages
{
    public class ForgotPasswordModel : PageModel
    {
        private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(10);

        [BindProperty]
        public ForgotPasswordInputModel Input { get; set; }

        public string ErrorMessage { get; set; }

        private readonly string _connectionString;
        private readonly EmailService _emailService;

        public ForgotPasswordModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _emailService = new EmailService(configuration);
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (Input == null || string.IsNullOrWhiteSpace(Input.Email))
            {
                ErrorMessage = "Por favor, insira um e-mail válido.";
                return Page();
            }

            string normalizedEmail = Input.Email.Trim();

            try
            {
                // Reset any previous recovery state
                HttpContext.Session.Remove("RecoveryCode");
                HttpContext.Session.Remove("RecoveryEmail");
                HttpContext.Session.Remove("RecoveryCodeExpiresAtUtc");
                HttpContext.Session.Remove("RecoveryAttempts");
                HttpContext.Session.SetString("RecoveryCodeVerified", "false");

                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    string query = "SELECT idPessoas FROM Usuario WHERE Email = @Email";
                    var user = dbConnection.QueryFirstOrDefault(query, new { Email = normalizedEmail });

                    if (user != null)
                    {
                        var code = CodeGenerator.GenerateRandomCode();

                        _emailService.SendEmail(
                            normalizedEmail,
                            "Código de Recuperação de Senha",
                            $"Seu código de recuperação de senha é: {code}\nEste código expira em 10 minutos.");

                        HttpContext.Session.SetString("RecoveryCode", code);
                        HttpContext.Session.SetString("RecoveryEmail", normalizedEmail);
                        HttpContext.Session.SetString("RecoveryCodeExpiresAtUtc", DateTime.UtcNow.Add(CodeLifetime).ToString("O"));
                        HttpContext.Session.SetInt32("RecoveryAttempts", 0);
                    }
                }

                // Always redirect to prevent account enumeration
                return RedirectToPage("/VerifyCodeModel");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao iniciar recuperação de senha: {ex.Message}");
                ErrorMessage = "Ocorreu um erro. Por favor, tente novamente.";
                return Page();
            }
        }
    }
}
