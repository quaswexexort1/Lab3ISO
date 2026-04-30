using Kursa4API.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Chapter09.dbcontext
{
    public static class AddDBContexts
    {
        public static IServiceCollection AddDBContext(
           this IServiceCollection services,
    string? connectionString = null)
        {
            if (connectionString == null)
            {
                SqlConnectionStringBuilder builder = new();

                builder.DataSource = ".";
                builder.InitialCatalog = "kursovayaa";
                builder.TrustServerCertificate = true;
                builder.MultipleActiveResultSets = true;

                // If using Azure SQL Edge.
                // builder.DataSource = "tcp:127.0.0.1,1433";

                // Because we want to fail fast. Default is 15 seconds.
                builder.ConnectTimeout = 3;

                // If using Windows Integrated authentication.
                builder.IntegratedSecurity = true;

                // If using SQL Server authentication.
                // builder.UserID = Environment.GetEnvironmentVariable("MY_SQL_USR");
                // builder.Password = Environment.GetEnvironmentVariable("MY_SQL_PWD");

                connectionString = builder.ConnectionString;
            }

            services.AddDbContext<KursovayaaContext>(options =>
            {
                options.UseSqlServer(connectionString);

                // Log to console when executing EF Core commands.
                options.LogTo(Console.WriteLine,
                  new[] { Microsoft.EntityFrameworkCore
          .Diagnostics.RelationalEventId.CommandExecuting });
            },
            // Register with a transient lifetime to avoid concurrency
            // issues with Blazor Server projects.
            contextLifetime: ServiceLifetime.Transient,
            optionsLifetime: ServiceLifetime.Transient);

            return services;
        }
    }
}