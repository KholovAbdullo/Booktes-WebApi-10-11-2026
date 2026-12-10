
using Domain.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace Infrastructure.Services;

public class SmtpEmailSender(IConfiguration config) : IEmailSender
{
    private readonly IConfiguration _config = config;

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(to))
            throw new ArgumentException("Recipient email is required.");

        var message = new MimeMessage();

        message.From.Add(
            MailboxAddress.Parse(_config["Smtp:From"]!)
        );

        message.To.Add(
            MailboxAddress.Parse(to)
        );

        message.Subject = subject;

        message.Body = new TextPart("html")
        {
            Text = body
        };

        using var client = new SmtpClient();

        try
        {
            var host = _config["Smtp:Host"]!;
            var port = int.Parse(_config["Smtp:Port"]!);

            await client.ConnectAsync(
                host,
                port,
                SecureSocketOptions.StartTls
            );

            await client.AuthenticateAsync(
                _config["Smtp:Username"]!,
                _config["Smtp:Password"]!
            );

            await client.SendAsync(message);
        }
        finally
        {
            if (client.IsConnected)
                await client.DisconnectAsync(true);
        }
    }
}
