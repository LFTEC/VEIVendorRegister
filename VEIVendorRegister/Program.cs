using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;

namespace VEIVendorRegister
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var builder = Host.CreateApplicationBuilder(args);
            var service = builder.Services;
            var configuration = builder.Configuration;

            var stageSAP = configuration.GetSection("Stage:SAP");
            service.Configure<Config>("StageSAP", stageSAP);


            service.AddHttpClient("SAP_QAS", client =>
            {
                client.BaseAddress 
            });
            Application.Run(new Form1());
        }
    }
}