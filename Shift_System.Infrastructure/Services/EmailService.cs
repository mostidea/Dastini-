using Microsoft.Extensions.Configuration;
using Shift_System.Application.DTOs.Email;
using Shift_System.Application.Interfaces;
using System.Net;
using System.Net.Mail;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }


    private string GetEmailTemplate(string subject, string body)
    {
        // Proje kök dizinini alır
        var rootPath = Directory.GetCurrentDirectory();
        string templatePath = Path.Combine(rootPath, _configuration["EmailTemplatePath"]);

        // Dosya yolunu kontrol etmek için log yazdırma
        Console.WriteLine("Email Template Path: " + templatePath);

        if (!File.Exists(templatePath))
        {
            throw new FileNotFoundException("Email template file not found.", templatePath);
        }

        var template = File.ReadAllText(templatePath);
        return template.Replace("{{ Subject }}", subject).Replace("{{ Body }}", body);
    }

    private SmtpClient ConfigureSmtpClient()
    {
        return new SmtpClient
        {
            Host = _configuration["SmtpSettings:Server"],
            Port = int.Parse(_configuration["SmtpSettings:Port"]),
            EnableSsl = bool.Parse(_configuration["SmtpSettings:EnableSsl"]),
            Credentials = new NetworkCredential(
                _configuration["SmtpSettings:Username"],
                _configuration["SmtpSettings:Password"]
            )
        };
    }

    public async Task SendAsync(EmailRequestDto request)
    {
        var emailContent = GetEmailTemplate(request.Subject, request.Body);

        using (var message = new MailMessage())
        {
            message.From = new MailAddress(request.From);
            message.To.Add(new MailAddress(request.To));
            message.Subject = request.Subject;
            message.Body = emailContent;
            message.IsBodyHtml = true;

            using (var smtpClient = ConfigureSmtpClient())
            {
                await smtpClient.SendMailAsync(message);
            }
        }
    }

    public async Task SendToMultipleAsync(IEnumerable<string> recipients, string subject, string body, string fromAddress)
    {
        var emailContent = GetEmailTemplate(subject, body);

        using (var smtpClient = ConfigureSmtpClient())
        {
            foreach (var recipient in recipients)
            {
                using (var message = new MailMessage())
                {
                    message.From = new MailAddress(fromAddress);
                    message.To.Add(new MailAddress(recipient));
                    message.Subject = subject;
                    message.Body = emailContent;
                    message.IsBodyHtml = true;

                    await smtpClient.SendMailAsync(message);
                }
            }
        }
    }
}
