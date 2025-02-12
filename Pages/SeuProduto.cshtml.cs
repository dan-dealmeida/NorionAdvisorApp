using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Dapper;
using NorionAdvisor.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Mvc;
using NorionAdvisor.Helpers;
using System.Text.Json;

namespace NorionAdvisor.Pages
{
    public class SeuProdutoModel : PageModel
    {
        private readonly string _connectionString;
        public ProdutoModel Produto { get; set; }
        public Familia Familia { get; set; }
        public decimal? PrecoExibir { get; set; }
        public decimal? DifalExibir { get; set; }
        public string? IdProjeto { get; set; }

        public SeuProdutoModel(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult OnGet(string partNumber)
        {

            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out UserModel user);
            HttpContext.Session.SetInt32("Nivel", 0);

            // if (sessionResult != null) // If it's not null, it means the user should be redirected to the login page
            // {
            //     return sessionResult;
            // }
            try
            {
                if (string.IsNullOrEmpty(partNumber))
                {
                    return RedirectToPage("/Error", new { message = "Produto não especificado." });
                }

                Produto = GetProdutoByPartNumber(partNumber);

                if (Produto == null)
                {
                    return RedirectToPage("/Error", new { message = "Produto não encontrado." });
                }

                Familia = GetFamiliaById(Produto.IdFamilia);
                
                if (Familia == null)
                {
                    return RedirectToPage("/Error", new { message = "Família do produto não encontrada." });
                }

                // Recuperar o valor de "revenda" da sessão
                int? revenda = HttpContext.Session.GetInt32("UserChoice");

                var companyData = HttpContext.Session.GetString("SelectedCompany");
                EmpresaModel? company = string.IsNullOrEmpty(companyData)
                    ? null
                    : System.Text.Json.JsonSerializer.Deserialize<EmpresaModel>(companyData);

                string sigla = company?.Sigla;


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
                

                // Example of retrieving IdProjeto from the session
                var projectData = HttpContext.Session.GetString("ProjectData");
                var project = !string.IsNullOrEmpty(projectData)
                    ? JsonSerializer.Deserialize<ProjetoModel>(projectData)
                    : null;

                IdProjeto = project?.IdProjeto; // Assign the IdProjeto value




                // Insert into database
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    string query = @"
                        INSERT INTO norion.advisor_result (project_ID, ID_usuario, ID_CNPJ, ID_produto, data_busca)
                        VALUES (@ProjectID, @UserID, @CNPJ, @ProductID, @Date)";

                    var parameters = new
                    {
                        ProjectID = IdProjeto,
                        UserID = user?.idPessoas, // Assuming `idPessoas` is the user ID
                        CNPJ = company.ID_CNPJ,
                        ProductID = Produto.IdProdutos, // Assuming `IdProduto` is the product ID
                        Date = DateTime.Now // Set the current date
                    };

                    dbConnection.Execute(query, parameters);
                }


                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in OnGet: {ex.Message}");
                return RedirectToPage("/Error", new { message = "Ocorreu um erro ao processar sua solicitação." });
            }
        }



        public IActionResult OnGetDownloadSuggestionET(string partNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(partNumber))
                {
                    return RedirectToPage("/Error", new { message = "Produto não especificado." });
                }

                Produto = GetProdutoByPartNumber(partNumber);

                if (Produto == null)
                {
                    return RedirectToPage("/Error", new { message = "Produto não encontrado." });
                }

                string sugestaoET = Produto.SugestaoET ?? "Sugestão não disponível";
                string content = $"<li>Sugestão ET: {sugestaoET}</li>";

                byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(content);
                var stream = new MemoryStream(byteArray);

                return File(stream, "text/html", IdProjeto + "suggestion.html");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in OnGetDownloadSuggestionET: {ex.Message}");
                return RedirectToPage("/Error", new { message = "Ocorreu um erro ao baixar o TR." });
            }
        }



        private ProdutoModel GetProdutoByPartNumber(string partNumber)
        {
            try
            {
                using (var dbConnection = new MySqlConnection(_connectionString))
                {
                    dbConnection.Open();

                    string query = "SELECT * FROM norion.produto WHERE PartNumber = @PartNumber";

                    var produto = dbConnection.QuerySingleOrDefault<ProdutoModel>(query, new { partNumber });

                    // Log the result to debug
                    if (produto != null)
                    {
                        Console.WriteLine($"Fetched Produto: {JsonSerializer.Serialize(produto)}");
                    }
                    else
                    {
                        Console.WriteLine("Produto not found.");
                    }

                    return produto;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving product: {ex.Message}");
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
                    string query = @"
                        SELECT idfamilias AS IdFamilia, 
                            nome AS Nome, 
                            url_img1 AS UrlImg1, 
                            url_img2 AS UrlImg2, 
                            url_img3 AS UrlImg3 
                        FROM norion.familia 
                        WHERE idfamilias = @IdFamilia";
                    var familia = dbConnection.QuerySingleOrDefault<Familia>(query, new { IdFamilia = idFamilia });

                    if (familia != null)
                    {
                        // familia.UrlImg1 = ConvertToDirectImageUrl(familia.UrlImg1);
                        familia.UrlImg1 = "https://res.cloudinary.com/det6egzss/image/upload/v1738007726/C%C3%B3pia_de_2024_EBT2402_0113_r6ahgo.png";
                        familia.UrlImg2 = "https://res.cloudinary.com/det6egzss/image/upload/v1738007722/C%C3%B3pia_de_2024_EBT2402_0121_ujnbfr.png";//familia.UrlImg2;
                        familia.UrlImg3 = "https://res.cloudinary.com/det6egzss/image/upload/v1738007720/C%C3%B3pia_de_2024_EBT2402_0124_ij4q0f.png";//familia.UrlImg3;
                    }

                    return familia;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar família: {ex.Message}");
                return null;
            }
        }


        private string ConvertToDirectImageUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return url;

            const string googleDrivePrefix = "https://drive.google.com/file/d/";
            const string googleDriveSuffix = "/view";

            if (url.StartsWith(googleDrivePrefix) && url.Contains(googleDriveSuffix))
            {
                var fileId = url.Replace(googleDrivePrefix, "").Split('/')[0];
                return $"https://drive.google.com/thumbnail?id={fileId}";
            }

            return url; // Return the original URL if it's not a Google Drive file link
        }


    }
}
