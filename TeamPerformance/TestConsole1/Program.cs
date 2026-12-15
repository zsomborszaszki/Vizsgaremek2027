using TeamPerformance.Core;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Services;

namespace TestConsole1;

class Program
{
    static async Task Main(string[] args)
    {
        IEmailSender smtpEmailSender = new SmtpEmailSender();

        var result = await smtpEmailSender.SendEmail(
            "zsombor.szaszki@gmail.com",
            "Email verification",
            "123543"
        );

        Console.WriteLine(result);
    }
}