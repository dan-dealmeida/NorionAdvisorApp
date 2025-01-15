using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace NorionAdvisor.Pages
{
    public class RevendaOrUsoModel : PageModel
    {
        public IActionResult OnPost(int choice)
        {
            // Save the choice as a boolean (1 for Revenda, 0 for Uso e Consumo)
            HttpContext.Session.SetInt32("UserChoice", choice);

            // Redirect to the next page
            return RedirectToPage("/ProjectDetailsModel"); // Replace with your actual next page
        }
    }
}
