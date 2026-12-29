using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NorionAdvisor.Helpers;
using NorionAdvisor.Models;

namespace NorionAdvisor.Pages
{
    public class RevendaOrUsoModel : PageModel
    {
        public IActionResult OnGet()
        {
            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out _);
            if (sessionResult != null)
            {
                return sessionResult;
            }

            return Page();
        }

        public IActionResult OnPost(int choice)
        {
            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out _);
            if (sessionResult != null)
            {
                return sessionResult;
            }

            if (choice != 0 && choice != 1)
            {
                return Page();
            }

            // Save the choice (1 for Revenda, 0 for Uso e Consumo)
            HttpContext.Session.SetInt32("UserChoice", choice);

            return RedirectToPage("/ProjectDetailsModel");
        }
    }
}
