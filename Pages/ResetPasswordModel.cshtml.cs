using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Dapper;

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

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Input.NewPassword) || string.IsNullOrEmpty(Input.ConfirmPassword))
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
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    var savedEmail = HttpContext.Session.GetString("RecoveryEmail");
                    if (string.IsNullOrEmpty(savedEmail))
                    {
                        ErrorMessage = "Sessão expirada. Por favor, solicite um novo código de recuperação.";
                        return RedirectToPage("/ForgotPassword");
                    }

                    string query = "UPDATE Usuario SET SenhaCalculadora = @NewPassword WHERE Email = @Email";
                    int rowsAffected = dbConnection.Execute(query, new { NewPassword = Input.NewPassword, Email = savedEmail });

                    if (rowsAffected > 0)
                    {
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
                Console.WriteLine($"Erro: {ex.Message}");
                ErrorMessage = "Ocorreu um erro. Por favor, tente novamente.";
                return Page();
            }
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
