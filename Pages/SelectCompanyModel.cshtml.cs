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

        private string redirectTo = "/QuizModel";

        private readonly string _connectionString;

        public SelectCompanyModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet()
        {
            // Use the helper class to validate session and get user data
            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out UserModel user);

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
            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    // Fetch the selected company based on the CNPJ
                    string query = @"
                        SELECT NomeEmpresa, CNPJ, `semIE?`, sigla 
                        FROM empresa 
                        WHERE CNPJ = @CNPJ";

                    var selectedCompany = dbConnection.QuerySingleOrDefault<EmpresaModel>(query, new { CNPJ = company });

                    if (selectedCompany != null)
                    {
                        // Retrieve existing data from the session

                        
                        var existingJson = HttpContext.Session.GetString("SelectedCompany");

                        EmpresaModel companyData;

                        
                        if (!string.IsNullOrEmpty(existingJson))
                        {
                            // Deserialize existing data and update it if needed
                            companyData = JsonSerializer.Deserialize<EmpresaModel>(existingJson);
                            companyData.NomeEmpresa = selectedCompany.NomeEmpresa; // Example of updating
                            companyData.CNPJ = selectedCompany.CNPJ;
                        }
                        else
                        {
                            // No existing data, use the selected company as-is
                            companyData = selectedCompany;
                        }

                        Console.WriteLine(companyData.SemIE);

                        if (companyData.Sigla!="SC" && companyData.SemIE == 0){// if IE : 0 if n IE: -1
                            redirectTo = "/RevendaOrUso";

                        }

                        // Serialize updated or new data and store it in session
                        var updatedJson = JsonSerializer.Serialize(companyData);

                        // Print the serialized JSON before saving to session
                        // Console.WriteLine("Serialized Company JSON:");
                        // Console.WriteLine(updatedJson);

                        HttpContext.Session.SetString("SelectedCompany", updatedJson);

                        // Print the session-stored JSON
                        var storedCompanyJson = HttpContext.Session.GetString("SelectedCompany");
                        // Console.WriteLine("Stored Company JSON from Session:");
                        // Console.WriteLine(storedCompanyJson);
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

            // Print user data and company data
            // Console.WriteLine("Final User Data:");
            // Console.WriteLine(HttpContext.Session.GetString("UserData"));
            // Console.WriteLine("Final Selected Company Data:");
            // Console.WriteLine(HttpContext.Session.GetString("SelectedCompany"));

            return RedirectToPage(redirectTo); 
        }
    }
}
