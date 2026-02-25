using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace HRMS.Infrastructure.Services;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string toEmail, string fullName, string password, string loginUrl);
    Task SendEmailAsync(string toEmail, string subject, string htmlBody);
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendWelcomeEmailAsync(
        string toEmail,
        string fullName,
        string password,
        string loginUrl)
    {
        var subject = "Welcome to HRMS — Your Login Credentials";

        var htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='utf-8' />
  <style>
    body {{ font-family: Arial, sans-serif; background: #f4f4f4; margin: 0; padding: 0; }}
    .container {{ max-width: 560px; margin: 40px auto; background: white;
                  border-radius: 12px; overflow: hidden;
                  box-shadow: 0 4px 20px rgba(0,0,0,0.08); }}
    .header {{ background: #0d6efd; padding: 32px 40px; text-align: center; }}
    .header h1 {{ color: white; margin: 0; font-size: 1.8rem; }}
    .header p  {{ color: rgba(255,255,255,0.8); margin: 6px 0 0; }}
    .body {{ padding: 36px 40px; }}
    .body h2 {{ font-size: 1.2rem; color: #1e293b; }}
    .credentials {{ background: #f8fafc; border: 1px solid #e2e8f0;
                    border-radius: 10px; padding: 20px 24px; margin: 20px 0; }}
    .cred-row {{ display: flex; justify-content: space-between;
                 padding: 8px 0; border-bottom: 1px solid #e2e8f0; }}
    .cred-row:last-child {{ border-bottom: none; }}
    .cred-label {{ color: #64748b; font-size: 0.9rem; }}
    .cred-value {{ font-weight: bold; color: #1e293b; font-family: monospace; }}
    .btn {{ display: block; width: fit-content; margin: 24px auto 0;
            background: #0d6efd; color: white; padding: 14px 36px;
            border-radius: 8px; text-decoration: none; font-weight: bold; }}
    .warning {{ background: #fffbeb; border: 1px solid #fcd34d;
                border-radius: 8px; padding: 14px 18px; margin: 20px 0;
                font-size: 0.88rem; color: #92400e; }}
    .footer {{ background: #f8fafc; padding: 20px 40px; text-align: center;
               color: #94a3b8; font-size: 0.82rem; }}
  </style>
</head>
<body>
  <div class='container'>
    <div class='header'>
      <h1>👋 Welcome to HRMS</h1>
      <p>Your account has been created</p>
    </div>
    <div class='body'>
      <h2>Hello, {fullName}!</h2>
      <p>Your HR Management System account is ready. Here are your login credentials:</p>

      <div class='credentials'>
        <div class='cred-row'>
          <span class='cred-label'>🌐 Login URL</span>
          <span class='cred-value'>{loginUrl}</span>
        </div>
        <div class='cred-row'>
          <span class='cred-label'>📧 Username</span>
          <span class='cred-value'>{toEmail}</span>
        </div>
        <div class='cred-row'>
          <span class='cred-label'>🔑 Password</span>
          <span class='cred-value'>{password}</span>
        </div>
      </div>

      <div class='warning'>
        ⚠️ <strong>Important:</strong> This is a temporary password.
        Please change it after your first login for security.
      </div>

      <a href='{loginUrl}' class='btn'>Login to HRMS →</a>
    </div>
    <div class='footer'>
      This is an automated email from HRMS. Please do not reply.<br/>
      If you did not expect this email, please contact your HR department.
    </div>
  </div>
</body>
</html>";

        await SendEmailAsync(toEmail, subject, htmlBody);
    }

    public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
    {
        var settings = _config.GetSection("EmailSettings");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(
            settings["SenderName"],
            settings["SenderEmail"]
        ));
        message.To.Add(new MailboxAddress("", toEmail));
        message.Subject = subject;

        message.Body = new TextPart("html") { Text = htmlBody };

        using var client = new SmtpClient();

        await client.ConnectAsync(
            settings["Host"],
            int.Parse(settings["Port"]!),
            SecureSocketOptions.StartTls
        );

        await client.AuthenticateAsync(
            settings["Username"],
            settings["Password"]
        );

        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
