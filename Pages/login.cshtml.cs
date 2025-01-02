using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Microsoft.AspNetCore.Http; // Add this namespace for session
using NorionAdvisor.Models;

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

                    // Check if user exists
                    string query = "SELECT idPessoas, nome, idEmpresas, Email, SenhaCalculadora FROM Usuario WHERE Email = @Email AND SenhaCalculadora = @Password";
                    var user = dbConnection.QueryFirstOrDefault(query, new { Email = Input.Username, Password = Input.Password });

                    if (user != null)
                    {
                        // Create JSON object for user data
                        var userData = new
                        {
                            idPessoas = user.idPessoas,
                            nome = user.nome,
                            idEmpresas = user.idEmpresas,
                            Email = user.Email
                        };

                        string json = JsonSerializer.Serialize(userData);

                        // Store the user JSON in session
                        HttpContext.Session.SetString("UserData", json); // Save JSON data to session

                        // Log JSON for demonstration purposes (replace with email sending logic)
                        Console.WriteLine("User Data JSON:");
                        Console.WriteLine(json);

                        return RedirectToPage("/SelectCompanyModel", new { idEmpresas = user.idEmpresas });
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
                // Log and display the error
                Console.WriteLine($"Error: {ex.Message}");
                ErrorMessage = "Ocorreu um erro durante o login. Por favor, tente novamente.";
                return Page();
            }
        }
    }
}
