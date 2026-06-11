using System.Net;
using System.Net.Mail;

namespace AutoSolution.Services
{
    public class EmailSettings
    {
        public string FromEmail { get; set; } = "";
        public string FromName { get; set; } = "";
        public string ToEmail { get; set; } = "";
        public string CcEmail { get; set; } = "";
        public string SmtpHost { get; set; } = "";
        public int SmtpPort { get; set; } = 587;
        public string AppPassword { get; set; } = "";
    }

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IConfiguration config)
        {
            _settings = config.GetSection("EmailSettings").Get<EmailSettings>()
                        ?? throw new InvalidOperationException("EmailSettings not configured.");
        }

        public async Task SendInquiryAsync(string name, string email, string phone, string message)
        {
            var body = $@"
<html>
<body style='font-family:Arial,sans-serif;background:#f4f4f4;padding:20px;'>
  <div style='max-width:600px;background:#fff;padding:24px;border-radius:8px;'>
    <h2 style='color:#0d6efd;'>New Garage Inquiry 🚗</h2>
    <hr/>
    <p><strong>Name:</strong> {name}</p>
    <p><strong>Email:</strong> {email}</p>
    <p><strong>Phone:</strong> {phone}</p>
    <p><strong>Message:</strong></p>
    <p style='background:#f9f9f9;padding:10px;border-left:4px solid #0d6efd;'>{message}</p>
    <p style='font-size:12px;color:#888;'>Submitted via Khalsa Motors website.</p>
  </div>
</body>
</html>";

            var mail = new MailMessage
            {
                From = new MailAddress(_settings.FromEmail, _settings.FromName),
                Subject = "New Garage Service Inquiry",
                Body = body,
                IsBodyHtml = true
            };
            mail.To.Add(_settings.ToEmail);
            if (!string.IsNullOrWhiteSpace(_settings.CcEmail))
                mail.CC.Add(_settings.CcEmail);

            using var smtp = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(_settings.FromEmail, _settings.AppPassword),
                EnableSsl = true
            };

            await smtp.SendMailAsync(mail);
        }
    }
}
