using Microsoft.AspNetCore.Http;
using NorionAdvisor.Helpers;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace NorionAdvisor.Services
{
    public class QuizEmailService
    {
        private readonly EmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public QuizEmailService(EmailService emailService, IHttpContextAccessor httpContextAccessor)
        {
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
        }

        public void SendQuizData(string email, string answers)
        {
            // Deserialize quiz answers
            var answerDict = JsonSerializer.Deserialize<Dictionary<string, string>>(answers);

            // Retrieve client and company data from session
            var session = _httpContextAccessor.HttpContext.Session;
            var clientName = session.GetString("ClientName") ?? "Client Name not set";
            var clientEmail = session.GetString("ClientEmail") ?? "Client Email not set";
            var companyName = session.GetString("CompanyName") ?? "Company Name not set";

            // Build email body
            var body = new StringBuilder();
            body.AppendLine("Client and Company Data:");
            body.AppendLine($"Client Name: {clientName}");
            body.AppendLine($"Client Email: {clientEmail}");
            body.AppendLine($"Company Name: {companyName}");
            body.AppendLine("\nQuiz Answers:");
            if (answerDict != null)
            {
                foreach (var answer in answerDict)
                {
                    body.AppendLine($"{answer.Key}: {answer.Value}");
                }
            }
            else
            {
                body.AppendLine("No answers provided.");
            }

            // Define the email subject
            var subject = "Client and Quiz Data";

            // Send the email
            _emailService.SendEmail(email, subject, body.ToString());
        }
    }
}
