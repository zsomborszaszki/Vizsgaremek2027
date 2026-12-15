using System.Net.Mail;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using TeamPerformance.Core.Interfaces;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace TeamPerformance.Core.Services;

public class SmtpEmailSender : IEmailSender
{
    
    public enum EmailSendingResults
    {
        Success,
        Failed
    }
    
    public async Task<SmtpEmailSender.EmailSendingResults> SendEmail(string email, string subject, string token)
    {
        var message = new MimeMessage();
        
        message.From.Add(new MailboxAddress("TeamPerformance","szazsombor2007@gmail.com"));
        
        message.To.Add(MailboxAddress.Parse(email));

        message.Subject = subject;
        
        message.Body = new TextPart("plain"){ Text = "Your verification code is: "+token};

        using var smtp = new SmtpClient();
        
        smtp.CheckCertificateRevocation = false;
        
        await smtp.ConnectAsync(
                "smtp.gmail.com",
                587,
                SecureSocketOptions.StartTls
                );
            
        await smtp.AuthenticateAsync(
            "szazsombor2007@gmail.com",
            "hsicrgaksusjaogh"
        );

        await smtp.SendAsync(message);

        await smtp.DisconnectAsync(true);
        
        return SmtpEmailSender.EmailSendingResults.Success;

    }
}