using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NorionAdvisor.Helpers;
using NorionAdvisor.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NorionAdvisor.Pages.Shared
{
    public class HeaderModel : PageModel
    {
        public string UserEmail { get; private set; }
        public List<MenuItem> NavigationMenu { get; private set; }

        public IActionResult OnGet()
        {
            // Valida a sessão do usuário
            IActionResult sessionResult = SessionHelper.ValidateUserSession(HttpContext, out UserModel user);

            if (sessionResult != null)
            {
                return sessionResult; // Redireciona para o login se a sessão for inválida
            }

            // Captura o email do usuário logado
            UserEmail = user?.Email;

            // Inicializa o menu de navegação
            NavigationMenu = GetNavigationMenu();
            return Page();
        }

        private List<MenuItem> GetNavigationMenu()
        {
            return new List<MenuItem>
            {
                new MenuItem { Title = "Fale Conosco", Url = Url.Page("/Contact"), CssClass = "nav-link text-dark" },
                new MenuItem { Title = "Privacidade", Url = Url.Page("/Privacy"), CssClass = "nav-link text-dark" }
            };
        }
    }

    public class MenuItem
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public string CssClass { get; set; }
    }
}
