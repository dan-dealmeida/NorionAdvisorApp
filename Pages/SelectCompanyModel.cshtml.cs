using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using NorionAdvisor.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Dapper;
using NorionAdvisor.Helpers; 

namespace NorionAdvisor.Pages
{
    public class SelectCompanyModel : PageModel
    {
        public string ErrorMessage { get; set; }
        public string UserData { get; set; }
        public List<EmpresaModel> Companies { get; set; }

        private string redirectTo = "/ProjectDetailsModel";

        private readonly string _connectionString;

        public SelectCompanyModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet()
        {
            // Use the helper class to validate session and get user data
            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out UserModel user);
            HttpContext.Session.SetInt32("Nivel", 0);

            if (sessionResult != null) // If it's not null, it means the user should be redirected to the login page
            {
                return sessionResult;
            }

            // If session is valid, proceed with the rest of the logic
            UserData = $"User Name: {user?.nome}, Company ID: {user?.idEmpresas}, Email: {user?.Email}";

            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    // Fetch companies related to the user's company ID
                    string query = @"
                        SELECT NomeEmpresa, CNPJ, sigla 
                        FROM empresa 
                        WHERE idEmpresas = @idEmpresas";

                    // Use Dapper to execute the query
                    Companies = dbConnection.Query<EmpresaModel>(query, new { idEmpresas = user?.idEmpresas }).ToList();

                }
            }
            catch (Exception ex)
            {
                // Log and display the error
                Console.WriteLine($"Error: {ex.Message}");
                ErrorMessage = "Ocorreu um erro ao buscar empresas. Por favor, tente novamente.";
                return Page();
            }

            return Page(); // Proceed with rendering the page
        }

       public IActionResult OnPost(string company)
        {
            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out UserModel user);
            if (sessionResult != null)
            {
                return sessionResult;
            }

            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    // Scope company lookup to the authenticated user's organization to prevent IDOR
                    string query = @"
                        SELECT NomeEmpresa, CNPJ, `semIE?` AS SemIE, sigla, ID_CNPJ 
                        FROM empresa 
                        WHERE CNPJ = @CNPJ AND idEmpresas = @idEmpresas";

                    var selectedCompany = dbConnection.QuerySingleOrDefault<EmpresaModel>(
                        query,
                        new { CNPJ = company, idEmpresas = user.idEmpresas });


                    if (selectedCompany != null)
                    {
                        // Serialize the selected company and store it in session
                        var updatedJson = JsonSerializer.Serialize(selectedCompany);
                        HttpContext.Session.SetString("SelectedCompany", updatedJson);

                        // Determine the redirect URL based on company conditions
                        if (selectedCompany.Sigla != "SC" && selectedCompany.SemIE == 0) // Check IE conditions
                        {
                            redirectTo = "/RevendaOrUso";
                        }
                    }
                    else
                    {
                        ErrorMessage = "Company not found.";
                        return Page();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                ErrorMessage = "Ocorreu um erro ao processar a seleção da empresa. Por favor, tente novamente.";
                return Page();
            }

            return RedirectToPage(redirectTo);
        }

    }
}
