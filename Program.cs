// See https://aka.ms/new-console-template for more information
using System;
using ConsoleApp1;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleApp1
{
    public class Mainz
    {
        private readonly ITest _test;

        public Mainz(ITest test)
        {
            _test = test;
        }

        public void Run()
        {
            Console.WriteLine("This is the Main method.");
            _test.DoSomething();
        }

        public static void Main(string[] args)
        {
            // Configure DI
            var services = new ServiceCollection();
            services.AddTransient<ITest, Test>();
            services.AddTransient<Mainz>();

            using var provider = services.BuildServiceProvider();

            // Resolve Mainz and run
            var app = provider.GetRequiredService<Mainz>();
            app.Run();
        }
    }
}