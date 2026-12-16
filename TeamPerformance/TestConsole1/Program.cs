using MySql.Data.MySqlClient;
using TeamPerformance.Core;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Models;
using TeamPerformance.Core.Services;
using TeamPerformance.Core.Validators;
using TeamPerformance.Infrastructure.Database;
using TeamPerformance.Infrastructure.Repositories;
using TeamPerformance.Infrastructure.Security;

namespace TestConsole1;

class Program
{
    
    static DatabaseConnection databaseConnection= new DatabaseConnection();
    static IUserRepository userRepository = new UserRepository();
    static IPasswordHasher passwordHasher = new PasswordHasher();
    static UserValidator validator = new UserValidator();
    static LoginService loginService = new LoginService(userRepository, passwordHasher, validator);
    private static IEmailSender emailSender = new SmtpEmailSender();
    static EmailVerificationService emailVerificationService = new EmailVerificationService(userRepository, emailSender);
    
    static async Task Main(string[] args)
    {
         //IEmailSender smtpEmailSender = new SmtpEmailSender();
        //
        // var result = await smtpEmailSender.SendEmail(
        //     "zsombor.szaszki@gmail.com",
        //     "Email verification",
        //     "123543"
        // );
        //
        // Console.WriteLine(result);
        
        //userRepository.CreateUser(databaseConnection.DataBaseConnection(),new User("Zsombor","Szaszki","zsombor.szaszki@gmail.com",passwordHasher.HashPassword("jelszo2345"),"36202487741",DateOnly.FromDateTime(DateTime.Now)));
        
        Console.WriteLine(loginService.Login(databaseConnection.DataBaseConnection(),"zsombor.szaszki@gmail.com","jelszo2345"));

        Console.WriteLine(await emailVerificationService.SendVerificationEmail(databaseConnection.DataBaseConnection(), "zsombor.szaszki@gmail.com"));
        
        Console.Write("Add meg az ellenőrző kódot: ");
        var token = Console.ReadLine();
        
        Console.WriteLine(emailVerificationService.VerifyEmailService(databaseConnection.DataBaseConnection(), "zsombor.szaszki@gmail.com", token));
    }
}