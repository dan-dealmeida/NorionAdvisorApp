using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NorionAdvisor.Helpers;

namespace NorionAdvisor.Pages
{
    public class ContactMessageModel : PageModel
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
    }
}
