using System;
using Microsoft.Extensions.DependencyInjection;
using DynamicMappingSystem.Core;
using DynamicMappingSystem.Mappings;

namespace DynamicMappingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var services = new ServiceCollection();

            // Register mapping strategies
            services.AddSingleton<IMappingStrategy, ModelToGoogleReservationMapper>();
            services.AddSingleton<IMappingStrategy, GoogleToModelReservationMapper>();

            // Register MapHandler which depends on IEnumerable<IMappingStrategy>
            services.AddSingleton<MapHandler>();

            // Register App
            services.AddSingleton<DynamicMappingSystem.Application.App>();

            var provider = services.BuildServiceProvider();
            var app = provider.GetRequiredService<DynamicMappingSystem.Application.App>();
            app.Run(args);
        }
    }
}
