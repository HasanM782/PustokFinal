using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;
using System.Net.Mail;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
namespace WebAppPustok.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            try
            {
                var host = _configuration["Email:Host"];
                var port = int.Parse(_configuration["Email:Port"]!);
                var username = _configuration["Email:Username"];
                var password = _configuration["Email:Password"];

                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(username));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;
                email.Body = new TextPart(TextFormat.Html) { Text = htmlContent };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(username, password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                _logger.LogInformation($"Email uğurla göndərildi: {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Email göndərilməsi xətası: {ex.Message}");
                return false;
            }
        }

        public async Task<string> LoadEmailTemplateAsync(string templatePath, Dictionary<string, string> replacements)
        {
            try
            {
                using var reader = new StreamReader(templatePath);
                string html = await reader.ReadToEndAsync();

                foreach (var replacement in replacements)
                {
                    html = html.Replace($"{{{{{replacement.Key}}}}}", replacement.Value);
                }

                return html;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Email template yüklənməsi xətası: {ex.Message}");
                return string.Empty;
            }
        }

        public async Task<bool> SendPasswordResetEmailAsync(string toEmail, string username, string resetLink)
        {
            var replacements = new Dictionary<string, string>
            {
                { "username", username },
                { "resetLink", resetLink }
            };

            string htmlContent = await LoadEmailTemplateAsync("wwwroot/templates/ResetPasswordTemplate.html", replacements);

            if (string.IsNullOrEmpty(htmlContent))
                return false;

            return await SendEmailAsync(toEmail, "WebAppPustok - şifrə Sıfırlama Tələbi", htmlContent);
        }

        public async Task<bool> SendEmailConfirmationAsync(string toEmail, string username, string confirmationLink)
        {
            var replacements = new Dictionary<string, string>
            {
                { "username", username },
                { "link", confirmationLink }
            };

            string htmlContent = await LoadEmailTemplateAsync("wwwroot/templates/EmailConfirmTemplate.html", replacements);

            if (string.IsNullOrEmpty(htmlContent))
                return false;

            return await SendEmailAsync(toEmail, "WebAppPustok - Email Təsdiqi", htmlContent);
        }
    }
}