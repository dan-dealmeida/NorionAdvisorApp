using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Dapper;
using System.Collections.Generic;
using NorionAdvisor.Models;
using NorionAdvisor.Services;
using NorionAdvisor.Helpers; // Add this for EmailService

namespace NorionAdvisor.Pages
{
    public class QuizModel : PageModel
    {
        public string ErrorMessage { get; set; }
        public List<MenuItem> MenuItems { get; set; }
        public int Nivel { get; set; }
        public string Titulo { get; set; }
        public string TituloAtual { get; set; }
        public string UserData { get; set; }


        private readonly string _connectionString;
        private readonly EmailService _emailService; // Add EmailService
        private readonly string? _notificationRecipient;

        public QuizModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            // Instanciar EmailService com base na configuração
            _emailService = new EmailService(configuration);
            _notificationRecipient = configuration["EmailSettings:NotificationRecipient"];
            //Titulo = "Tipo";
        }

        public IActionResult OnGet()
        {
            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out UserModel user);
            if (sessionResult != null) // If it's not null, it means the user should be redirected to the login page
            {
                return sessionResult;
            }
            TituloAtual = Titulo;

            Nivel = HttpContext.Session.GetInt32("Nivel") ?? 0;

            if (Nivel != 0)
            {
                Titulo = HttpContext.Session.GetString("Titulo") ?? "Tipo";
            }

            MenuItems = GetMenuItemsByNivel(Nivel);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(string selectedOption)
        {
            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out _);
            if (sessionResult != null)
            {
                return sessionResult;
            }

            if (string.IsNullOrWhiteSpace(selectedOption))
            {
                return RedirectToPage();
            }

            Nivel = HttpContext.Session.GetInt32("Nivel") ?? 0;

            if (string.IsNullOrEmpty(Titulo))
            {
                Titulo = HttpContext.Session.GetString("Titulo") ?? "Tipo";
            }

            
            StoreAnswerInSession(Titulo, selectedOption); // store in session
            Titulo = GetTextoForNivel(Nivel,selectedOption) ?? "escolha uma opção";
            

            if (!string.IsNullOrEmpty(Titulo) && Titulo.StartsWith("#"))
            {
                var answers = HttpContext.Session.GetString("Answers");
                string partNumber = Titulo.TrimStart('#');
                if (!string.IsNullOrWhiteSpace(_notificationRecipient))
                {
                    await SendAnswersByEmail(_notificationRecipient, answers, partNumber);
                }

                if (partNumber.Equals("Outros", StringComparison.OrdinalIgnoreCase))
                {
                    // Redirect to a different page for "Outros"
                    return RedirectToPage("ContactMessage");
                }

                return RedirectToPage("SeuProduto", new { partNumber });
            }

            int proximoNivel = GetProximoNivel(selectedOption);

            

            HttpContext.Session.SetString("Titulo", Titulo);
            

            HttpContext.Session.SetInt32("Nivel", proximoNivel);

            

            return RedirectToPage();
        }

        private List<MenuItem> GetMenuItemsByNivel(int nivel)
        {
            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();
                    string query = "SELECT Nome, ProximoNivel FROM Menu WHERE Nivel = @Nivel ORDER BY Ordem";
                    return dbConnection.Query<MenuItem>(query, new { Nivel = nivel }).AsList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar opções de menu: {ex.Message}");
                return new List<MenuItem>();
            }
        }

        private int GetProximoNivel(string selectedOption)
        {
            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();
                    string query = "SELECT ProximoNivel FROM Menu WHERE Nome = @Nome";
                    return dbConnection.QuerySingleOrDefault<int>(query, new { Nome = selectedOption });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar próximo nível: {ex.Message}");
                return 0; // Default to level 0 if error occurs
            }
        }

        private string GetTextoForNivel(int nivel, string selectedOption)
        {

            //Console.WriteLine(nivel +"/ " +selectedOption);
            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();
                    string query = "SELECT Texto FROM Menu WHERE Nivel = @Nivel AND Nome = @Nome";
                    return dbConnection.QuerySingleOrDefault<string>(query, new { Nivel = nivel, Nome = selectedOption });
                    
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar texto: {ex.Message}");
                return null;
            }
        }


        private void StoreAnswerInSession(string question, string answer)
        {
            var answers = HttpContext.Session.GetString("Answers");
            var answerDict = string.IsNullOrEmpty(answers)
                ? new Dictionary<string, string>()
                : JsonSerializer.Deserialize<Dictionary<string, string>>(answers);

            answerDict[question] = answer;

            string updatedAnswers = JsonSerializer.Serialize(answerDict);
            HttpContext.Session.SetString("Answers", updatedAnswers);
        }

        public async Task SendAnswersByEmail(string email, string answers, string partNumber)
        {
            // Retrieve user data from the session
            var userData = HttpContext.Session.GetString("UserData");
            UserModel? user = string.IsNullOrEmpty(userData)
                ? null
                : JsonSerializer.Deserialize<UserModel>(userData);

            // Retrieve company data from the session
            var companyData = HttpContext.Session.GetString("SelectedCompany");
            EmpresaModel? company = string.IsNullOrEmpty(companyData)
                ? null
                : JsonSerializer.Deserialize<EmpresaModel>(companyData);

            // Retrieve project data from the session
            var projectDataJson = HttpContext.Session.GetString("ProjectData");
            ProjetoModel? projectData = string.IsNullOrEmpty(projectDataJson)
                ? null
                : JsonSerializer.Deserialize<ProjetoModel>(projectDataJson);

            // Deserialize quiz answers
            var answerDict = JsonSerializer.Deserialize<Dictionary<string, string>>(answers);

            // Build the email body
            var body = new System.Text.StringBuilder();
            body.AppendLine("User Data:");
            if (user != null)
            {
                body.AppendLine($"Name: {user.nome}");
                body.AppendLine($"Email: {user.Email}");
                body.AppendLine($"Company ID: {user.idEmpresas}");
            }
            else
            {
                body.AppendLine("No user data available.");
            }

            body.AppendLine("\nCompany Data:");
            if (company != null)
            {
                body.AppendLine($"Company Name: {company.NomeEmpresa}");
                body.AppendLine($"CNPJ: {company.CNPJ}");
                body.AppendLine($"Estado: {company.Sigla}");
            }
            else
            {
                body.AppendLine("No company data available.");
            }

            body.AppendLine("\nProject Data:");
            if (projectData != null)
            {
                body.AppendLine($"Project ID: {projectData.IdProjeto}");
                body.AppendLine($"Project Name: {projectData.NomeProjeto}");
                body.AppendLine($"Client CNPJ: {projectData.CnpjCliente}");
            }
            else
            {
                body.AppendLine("No project data available.");
            }

            body.AppendLine("\nQuiz Answers:");
            if (answerDict != null)
            {
                foreach (var answer in answerDict)
                {
                    body.AppendLine($"{answer.Key}: {answer.Value}");
                }
            }
            else
            {
                body.AppendLine("No quiz answers provided.");
            }

            body.AppendLine("\nRecomendado:");
            if (!string.IsNullOrEmpty(partNumber))
            {
                body.AppendLine(partNumber);
            }
            else
            {
                body.AppendLine("No recommendations provided.");
            }

            // Define the email subject
            var subject = "Uma nova requisição acaba de ser feita!";

            // Send the email asynchronously
            await _emailService.SendEmailAsync(email, subject, body.ToString());
        }

    }
}
