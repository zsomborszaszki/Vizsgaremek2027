using TeamPerformance.Core;
using TeamPerformance.Core.Interfaces;
using TeamPerformance.Core.Services;
using TeamPerformance.Core.Validators;
using TeamPerformance.Infrastructure.Repositories;
using TeamPerformance.Infrastructure.Security;

namespace TeamPerformance.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}