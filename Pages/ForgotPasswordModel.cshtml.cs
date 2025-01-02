using Dapper;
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
        [BindProperty]
        public ForgotPasswordInputModel Input { get; set; }

        public string ErrorMessage { get; set; }

        private readonly string _connectionString;
        private readonly EmailService _emailService;

        public ForgotPasswordModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");

            // Instanciar EmailService com base na configuração
            _emailService = new EmailService(configuration);
        }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Input.Email))
            {
                ErrorMessage = "Por favor, insira um e-mail válido.";
                return Page();
            }

            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    // Verificar se o e-mail existe no banco de dados
                    string query = "SELECT idPessoas FROM Usuario WHERE Email = @Email";
                    var user = dbConnection.QueryFirstOrDefault(query, new { Email = Input.Email });

                    if (user != null)
                    {
                        // Gerar o código de recuperação
                        var code = CodeGenerator.GenerateRandomCode();

                        // Enviar o código por e-mail
                        _emailService.SendEmail(Input.Email, "Código de Recuperação de Senha", 
                            $"Seu código de recuperação de senha é: {code}");

                        // Salvar o código e o e-mail na sessão
                        HttpContext.Session.SetString("RecoveryCode", code);
                        HttpContext.Session.SetString("RecoveryEmail", Input.Email);

                        return RedirectToPage("/VerifyCodeModel"); // Redirecionar para a página de código
                    }
                    else
                    {
                        ErrorMessage = "E-mail não encontrado.";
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
    }

}
