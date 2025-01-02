using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Dapper;
using NorionAdvisor.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace NorionAdvisor.Pages
{
    public class SeuProdutoModel : PageModel
    {
        private readonly string _connectionString;
        public Produto Produto { get; set; }

        public SeuProdutoModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet(string partNumber)
        {
            if (string.IsNullOrEmpty(partNumber))
            {
                return NotFound("Produto não especificado.");
            }

            Produto = GetProdutoByPartNumber(partNumber);

            if (Produto == null)
            {
                return NotFound("Produto não encontrado.");
            }

            return Page();
        }

        private Produto GetProdutoByPartNumber(string partNumber)
        {
            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    // Fetch product details based on partnumber
                    string query = "SELECT * FROM norion.produto WHERE partnumber LIKE CONCAT('%', @partnumber, '%')";
                    return dbConnection.QuerySingleOrDefault<Produto>(query, new { partNumber });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar produto: {ex.Message}");
                return null;
            }
        }
    }
}
