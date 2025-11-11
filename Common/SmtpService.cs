using System.Net.Mail;
using System.Net;

namespace RATI_SHOP.Common;

public class SmtpService
{
    private readonly string _email;
    private readonly string _password;

    public SmtpService(IConfiguration configuration)
    {
        _email = configuration["SMTP:Email"]!;
        _password = configuration["SMTP:Password"]!;
    }

    public async Task SendEmail(string subject, string email, string body)
    {
        using var mail = new MailMessage();
        mail.From = new MailAddress(_email, "Ratis shop");
        mail.IsBodyHtml = true;
        mail.Subject = subject;
        mail.To.Add(email);
        mail.Body = body;

        var smtpClient = new SmtpClient("smtp.gmail.com")
        {
            Port = 587,
            EnableSsl = true,
            Credentials = new NetworkCredential(_email, _password),
        };

        await smtpClient.SendMailAsync(mail);
    }
}