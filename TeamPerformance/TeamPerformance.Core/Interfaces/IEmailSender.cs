using TeamPerformance.Core.Services;

namespace TeamPerformance.Core.Interfaces;

public interface IEmailSender
{
    Task<SmtpEmailSender.EmailSendingResults> SendEmail(string email, string subject, string token);
}