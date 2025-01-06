using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace NorionAdvisor.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IConfiguration _configuration;

    public string? ConnectionStatus { get; private set; }

    public IndexModel(ILogger<IndexModel> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public void OnGet()
    {
        // var connectionString = _configuration.GetConnectionString("DefaultConnection");

        // // Log the connection string (for debugging)
        // _logger.LogInformation($"Connection string: {connectionString}");

        // try
        // {
        //     using (var connection = new MySqlConnection(connectionString))
        //     {
        //         connection.Open();
        //         ConnectionStatus = "Connection successful!";
        //     }
        // }
        // catch (Exception ex)
        // {
        //     ConnectionStatus = $"Connection failed: {ex.Message}";
        // }
    }
}
