using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Http;
using NorionAdvisor.Models;
using NorionAdvisor.Utilities;

namespace NorionAdvisor.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginInputModel Input { get; set; }

        public string ErrorMessage { get; set; }

        private readonly string _connectionString;

        public LoginModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void OnGet()
        {
            // Clear all session data
            HttpContext.Session.Clear();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                ErrorMessage = "Por favor, preencha os campos corretamente.";
                return Page();
            }

            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    string query = "SELECT idPessoas, nome, idEmpresas, Email, SenhaCalculadora FROM Usuario WHERE Email = @Email";
                    var user = dbConnection.QueryFirstOrDefault<LoginUserRecord>(query, new { Email = Input.Username });

                    if (user != null && PasswordHasher.VerifyPassword(Input.Password, user.SenhaCalculadora, out bool needsRehash))
                    {
                        if (needsRehash)
                        {
                            string upgradedHash = PasswordHasher.HashPassword(Input.Password);
                            dbConnection.Execute(
                                "UPDATE Usuario SET SenhaCalculadora = @Hash WHERE idPessoas = @Id",
                                new { Hash = upgradedHash, Id = user.idPessoas });
                        }

                        // Rotate session state before storing authenticated identity
                        HttpContext.Session.Clear();

                        var userData = new
                        {
                            idPessoas = user.idPessoas,
                            nome = user.nome,
                            idEmpresas = user.idEmpresas,
                            Email = user.Email
                        };

                        string json = JsonSerializer.Serialize(userData);
                        HttpContext.Session.SetString("UserData", json);

                        return RedirectToPage("/SelectCompanyModel");
                    }
                    else
                    {
                        ErrorMessage = "Usuário ou senha incorretos.";
                        return Page();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login: {ex.Message}");
                ErrorMessage = "Ocorreu um erro durante o login. Por favor, tente novamente.";
                return Page();
            }
        }

        private sealed class LoginUserRecord
        {
            public int idPessoas { get; set; }
            public string nome { get; set; } = string.Empty;
            public int idEmpresas { get; set; }
            public string Email { get; set; } = string.Empty;
            public string SenhaCalculadora { get; set; } = string.Empty;
        }
    }
}
