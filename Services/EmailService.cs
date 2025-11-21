using Microsoft.Extensions.Options;
using SistemaDecitas.Models.Settings;
using System.Net;
using System.Net.Mail;

namespace SistemaDecitas.Services
{
    public class EmailService(IOptions<smtpSettings> smtpOptions) : IEmailServices
    {
        private readonly smtpSettings _smtp = smtpOptions.Value;

        public void SendPasswordResetEmail(string toEmail, string body)
        {
            using var client = new SmtpClient(_smtp.Host, _smtp.Port)
            {
                Credentials = new NetworkCredential(_smtp.User, _smtp.Password),
                EnableSsl = _smtp.EnableSsl
            };

            var mail = new MailMessage
            {
                From = new MailAddress(_smtp.User, "Soporte de Autenticación"),
                Subject = "Token de Confirmación / Recuperación",
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);
            client.Send(mail);
        }
    }
}
