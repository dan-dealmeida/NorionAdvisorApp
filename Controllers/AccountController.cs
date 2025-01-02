using Microsoft.AspNetCore.Mvc;

namespace NorionAdvisor.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Logout()
        {
            // Clear the session data
            HttpContext.Session.Clear();

            // Redirect to the login page
            return RedirectToPage("/Login");
        }
    }
}
