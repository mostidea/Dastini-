using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Shift_System.Application.DTOs.Email;

namespace Shift_System.Application.Interfaces
{
  public interface IEmailService
  {
    Task SendAsync(EmailRequestDto request);
    Task SendToMultipleAsync(IEnumerable<string> recipients, string subject, string content, string fromAddress);
  }

  public class EmailService : IEmailService
  {
    private readonly IConfiguration _configuration;
    private readonly string _senderEmail;
    private readonly string _senderName;
    private readonly string _smtpServer;
    private readonly int _smtpPort;
    private readonly string _smtpUsername;
    private readonly string _smtpPassword;
    private readonly bool _enableSsl;
    private readonly string _templatePath;

    public EmailService(IConfiguration configuration)
    {
      _configuration = configuration;
      _senderEmail = _configuration["SmtpSettings:SenderEmail"];
      _senderName = _configuration["SmtpSettings:SenderName"];
      _smtpServer = _configuration["SmtpSettings:Server"];
      _smtpPort = int.Parse(_configuration["SmtpSettings:Port"]);
      _smtpUsername = _configuration["SmtpSettings:Username"];
      _smtpPassword = _configuration["SmtpSettings:Password"];
      _enableSsl = bool.Parse(_configuration["SmtpSettings:EnableSsl"]);
      _templatePath = _configuration["EmailTemplatePath"];
    }

    private string GetEmailTemplate(string subject, string body)
    {
      try
      {
        string rootPath = Directory.GetCurrentDirectory();
        string fullTemplatePath = Path.Combine(rootPath, _templatePath);

        if (!File.Exists(fullTemplatePath))
        {
          throw new FileNotFoundException("Email template file not found.", fullTemplatePath);
        }

        var template = File.ReadAllText(fullTemplatePath);
        return template.Replace("{{ Subject }}", subject).Replace("{{ Body }}", body);
      }
      catch (Exception ex)
      {
        Console.WriteLine("Error loading email template: " + ex.Message);
        return body; // Şablon yüklenemezse sadece gövdeyi gönder
      }
    }

    private SmtpClient ConfigureSmtpClient()
    {
      return new SmtpClient
      {
        Host = _smtpServer,
        Port = _smtpPort,
        EnableSsl = _enableSsl,
        UseDefaultCredentials = false, // Önemli: Gmail için false olmalı
        Credentials = new NetworkCredential(_smtpUsername, _smtpPassword)
      };
    }

    public async Task SendAsync(EmailRequestDto request)
    {
      try
      {
        var emailContent = GetEmailTemplate(request.Subject, request.Body);

        using var smtpClient = ConfigureSmtpClient();
        using var message = new MailMessage
        {
          From = new MailAddress(_senderEmail, _senderName),
          Subject = request.Subject,
          Body = emailContent,
          IsBodyHtml = true
        };

        message.To.Add(new MailAddress(request.To));

        await smtpClient.SendMailAsync(message);
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Email sending failed: {ex.Message}");
        throw;
      }
    }

    public async Task SendToMultipleAsync(IEnumerable<string> recipients, string subject, string body, string fromAddress)
    {
      try
      {
        var emailContent = GetEmailTemplate(subject, body);
        using var smtpClient = ConfigureSmtpClient();

        foreach (var recipient in recipients)
        {
          using var message = new MailMessage
          {
            From = new MailAddress(_senderEmail, _senderName),
            Subject = subject,
            Body = emailContent,
            IsBodyHtml = true
          };
          message.To.Add(new MailAddress(recipient));

          await smtpClient.SendMailAsync(message);
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Bulk email sending failed: {ex.Message}");
        throw;
      }
    }
  }
}
