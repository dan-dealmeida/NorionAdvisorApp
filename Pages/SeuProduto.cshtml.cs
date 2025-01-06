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
        public Familia Familia { get; set; }
        public decimal? PrecoExibir { get; set; }
        public decimal? DifalExibir { get; set; }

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

            Familia = GetFamiliaById(Produto.IdFamilia);

            if (Familia == null)
            {
                return NotFound("Família do produto não encontrada.");
            }

            // Recuperar o valor de "revenda" da sessão
            int? revenda = HttpContext.Session.GetInt32("UserChoice");

            var companyData = HttpContext.Session.GetString("SelectedCompany");
            EmpresaModel? company = string.IsNullOrEmpty(companyData)
                ? null
                : System.Text.Json.JsonSerializer.Deserialize<EmpresaModel>(companyData);

            string sigla = company.Sigla;

            // Determinar preço e DIFAL a exibir
            if (revenda == null)
            {
                if (sigla == "SC")
                {
                    PrecoExibir = Produto.ValorSC;
                }
                else
                {
                    PrecoExibir = Produto.ValorOutrosUsoConsumo + Produto.Difal;
                }
            }
            else if (revenda == 1)
            {
                PrecoExibir = Produto.ValorOutrosRevenda;
            }
            else if (revenda == 0)
            {
                PrecoExibir = Produto.ValorOutrosUsoConsumo;
                DifalExibir = Produto.Difal;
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

        private Familia GetFamiliaById(int idFamilia)
        {
            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    // Fetch family details based on idfamilia
                    string query = @"
                        SELECT nome, url_img1, url_img2, url_img3 
                        FROM norion.familia 
                        WHERE idfamilias = @IdFamilia";
                    return dbConnection.QuerySingleOrDefault<Familia>(query, new { IdFamilia = idFamilia });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar família: {ex.Message}");
                return null;
            }
        }
    }

}
