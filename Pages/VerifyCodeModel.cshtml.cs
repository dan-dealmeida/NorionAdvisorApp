using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NorionAdvisor.Models;

namespace NorionAdvisor.Pages
{
    public class VerifyCodeModel : PageModel
    {
        [BindProperty]
        public VerifyCodeInputModel Input { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Input.Code))
            {
                ErrorMessage = "Por favor, insira o código de recuperação.";
                return Page();
            }

            try
            {
                // Obter o código salvo na sessão
                var savedCode = HttpContext.Session.GetString("RecoveryCode");
                var savedEmail = HttpContext.Session.GetString("RecoveryEmail");

                if (savedCode == null || savedEmail == null)
                {
                    ErrorMessage = "Sessão expirada. Por favor, solicite um novo código.";
                    return RedirectToPage("/ForgotPassword");
                }

                if (Input.Code == savedCode)
                {
                    // Código está correto, redirecionar para redefinição de senha
                    return RedirectToPage("/ResetPasswordModel");
                }
                else
                {
                    ErrorMessage = "Código incorreto. Por favor, tente novamente.";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
                ErrorMessage = "Ocorreu um erro. Por favor, tente novamente.";
                return Page();
            }
        }
    }

    
}
