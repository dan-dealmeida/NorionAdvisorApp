using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http; 
using System.Text.Json;
using NorionAdvisor.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using Dapper;

namespace NorionAdvisor.Pages
{
    public class SelectCompanyModel : PageModel
    {
        public string ErrorMessage { get; set; }
        public string UserData { get; set; }
        public List<EmpresaModel> Companies { get; set; }

        private readonly string _connectionString;

        public SelectCompanyModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet()
        {
            // Retrieve user data from session
            string userDataJson = HttpContext.Session.GetString("UserData");

            if (!string.IsNullOrEmpty(userDataJson))
            {
                // Deserialize JSON into an object
                var userData = JsonSerializer.Deserialize<UserModel>(userDataJson);

                // Print user data for debugging
                Console.WriteLine("User Data from Session:");
                Console.WriteLine(userDataJson);

                // Use the user data (e.g., store in a property or use in logic)
                UserData = $"User Name: {userData?.nome}, Company ID: {userData?.idEmpresas}, Email: {userData?.Email}";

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
                        Companies = dbConnection.Query<EmpresaModel>(query, new { idEmpresas = userData?.idEmpresas }).ToList();

                        // Print company data for debugging
                        Console.WriteLine("Fetched Companies:");
                        Companies.ForEach(company =>
                        {
                            Console.WriteLine(JsonSerializer.Serialize(company));
                        });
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
            else
            {
                // Redirect to the Login page if session data is not present
                return RedirectToPage("/Login");
            }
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

                        // Serialize updated or new data and store it in session
                        var updatedJson = JsonSerializer.Serialize(companyData);

                        // Print the serialized JSON before saving to session
                        Console.WriteLine("Serialized Company JSON:");
                        Console.WriteLine(updatedJson);

                        HttpContext.Session.SetString("SelectedCompany", updatedJson);

                        // Print the session-stored JSON
                        var storedCompanyJson = HttpContext.Session.GetString("SelectedCompany");
                        Console.WriteLine("Stored Company JSON from Session:");
                        Console.WriteLine(storedCompanyJson);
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
            Console.WriteLine("Final User Data:");
            Console.WriteLine(HttpContext.Session.GetString("UserData"));
            Console.WriteLine("Final Selected Company Data:");
            Console.WriteLine(HttpContext.Session.GetString("SelectedCompany"));

            return Page();  // Proceed with rendering the page
        }
    }
}
