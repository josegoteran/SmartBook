using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBook.Infrastructure.Email;

public class EmailService
{
    private readonly IConfiguration _config;
    public EmailService(IConfiguration config) => _config = config;

    public async Task SendEmailAsync(string to, string subject, string htmlBody)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(_config["Email:FromName"], _config["Email:From"]));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;
        email.Body = new TextPart("html") { Text = htmlBody };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_config["Email:SmtpHost"], int.Parse(_config["Email:Port"]!), MailKit.Security.SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_config["Email:User"], _config["Email:Pass"]);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }



    public async Task SendEmailWithAttachmentAsync(
    string to,
    string subject,
    string html,
    byte[] attachmentBytes,
    string attachmentName)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(_config["Email:FromName"], _config["Email:From"]));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;

        var builder = new BodyBuilder
        {
            HtmlBody = html
        };

        // Adjuntar PDF
        builder.Attachments.Add(attachmentName, attachmentBytes);

        email.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(
            _config["Email:SmtpHost"],
            int.Parse(_config["Email:Port"]!),
            SecureSocketOptions.StartTls
        );

        await smtp.AuthenticateAsync(_config["Email:User"], _config["Email:Pass"]);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }



}

