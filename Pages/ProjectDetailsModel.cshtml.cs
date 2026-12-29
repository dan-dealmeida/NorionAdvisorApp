using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NorionAdvisor.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace NorionAdvisor.Pages
{
    public class ProjectDetailsModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "O nome do projeto é obrigatório.")]
        public string ProjectName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "O CNPJ do cliente final é obrigatório.")]
        [RegularExpression(@"\d{14}", ErrorMessage = "O CNPJ deve conter 14 dígitos.")]
        public string CNPJ { get; set; }

        public string UserData { get; set; }

        public IActionResult OnGet()
        {
            IActionResult sessionResult = Helpers.SessionHelper.ValidateUserSession(HttpContext, out UserModel user);
            if (sessionResult != null) // If it's not null, it means the user should be redirected to the login page
            {
                return sessionResult;
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            IActionResult sessionResult = Helpers.SessionHelper.ValidateUserSession(HttpContext, out _);
            if (sessionResult != null)
            {
                return sessionResult;
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Create a JSON object for project data
            var projectData = new
            {
                IdProjeto = Guid.NewGuid().ToString(),
                NomeProjeto = ProjectName,
                CnpjCliente = CNPJ
            };

            string json = JsonSerializer.Serialize(projectData);

            // Store the project JSON in session
            HttpContext.Session.SetString("ProjectData", json);

            TempData["SuccessMessage"] = $"Projeto '{projectData.NomeProjeto}' associado ao CNPJ '{projectData.CnpjCliente}' foi registrado com sucesso!";
            return RedirectToPage("/QuizModel");
        }
    }
}
