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
        
        string htmlBody = $@"
            <!DOCTYPE html>
            <html lang='hu'>
            <head>
                <meta charset='UTF-8'>
            </head>
            <body style='margin: 0; padding: 40px 20px; font-family: Arial, sans-serif; background-color: #f5f5f5;'>

                <div style='max-width: 500px; margin: auto; padding: 35px;
                            background-color: white; text-align: center;
                            border-radius: 8px;'>

                    <h2 style='color: #333; font-weight: normal;'>
                        Email-cím megerősítése
                    </h2>

                    <p style='color: #666; font-size: 15px;'>
                        A regisztráció befejezéséhez használd az alábbi megerősítő kódot:
                    </p>

                    <div style='margin: 30px 0; padding: 20px;
                                background-color: #f5f5f5; border-radius: 6px;'>

                        <span style='font-size: 32px; font-weight: bold;
                                     letter-spacing: 8px; color: #222;'>
                            {token}
                        </span>

                    </div>

                    <p style='color: #888; font-size: 13px;'>
                        A kód 15 percig érvényes.
                    </p>

                    <p style='color: #aaa; font-size: 12px; margin-top: 25px;'>
                        Ha nem te kezdeményezted a regisztrációt, hagyd figyelmen kívül ezt az emailt.
                    </p>

                </div>

            </body>
            </html>";
        
        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = htmlBody
        };

        message.Body = bodyBuilder.ToMessageBody();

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