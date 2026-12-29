using Microsoft.Extensions.Configuration;
using System;
using System.Net.Mail;

namespace NorionAdvisor.Services
{
    public class EmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _senderEmail;
        private readonly string _senderPassword;

        public EmailService(IConfiguration configuration)
        {
            var emailSettings = configuration.GetSection("EmailSettings");
            _smtpServer = emailSettings["SmtpServer"] ?? string.Empty;
            _smtpPort = int.TryParse(emailSettings["SmtpPort"], out var port) ? port : 587;
            _senderEmail = emailSettings["SenderEmail"] ?? string.Empty;
            _senderPassword = emailSettings["SenderPassword"] ?? string.Empty;
        }

        public void SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                using (var smtp = new SmtpClient(_smtpServer))
                {
                    smtp.Port = _smtpPort;
                    smtp.Credentials = new System.Net.NetworkCredential(_senderEmail, _senderPassword);
                    smtp.EnableSsl = true;

                    var mail = new MailMessage
                    {
                        From = new MailAddress(_senderEmail),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = false,
                    };

                    mail.To.Add(toEmail);
                    smtp.Send(mail);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar e-mail: {ex.Message}");
                throw;
            }
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                using (var smtp = new SmtpClient(_smtpServer))
                {
                    smtp.Port = _smtpPort;
                    smtp.Credentials = new System.Net.NetworkCredential(_senderEmail, _senderPassword);
                    smtp.EnableSsl = true;

                    var mail = new MailMessage
                    {
                        From = new MailAddress(_senderEmail),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = false,
                    };

                    mail.To.Add(toEmail);
                    await smtp.SendMailAsync(mail);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar e-mail: {ex.Message}");
                throw;
            }
        }
    }
}
