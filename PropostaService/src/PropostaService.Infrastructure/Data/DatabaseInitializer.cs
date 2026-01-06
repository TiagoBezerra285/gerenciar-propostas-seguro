using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace PropostaService.Infrastructure.Data;

public static class DatabaseInitializer
{
    public static void Initialize(PropostaDbContext context, ILogger logger)
    {
        try
        {
            // Tenta aplicar migrations primeiro (melhor prática)
            if (context.Database.GetPendingMigrations().Any())
            {
                logger.LogInformation("Applying database migrations...");
                context.Database.Migrate();
                logger.LogInformation("Database migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("No pending migrations. Database is up to date.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error applying migrations. Attempting to create database using EnsureCreated...");
            
            // Fallback: usa EnsureCreated se migrations falharem
            try
            {
                context.Database.EnsureCreated();
                logger.LogWarning("Database created using EnsureCreated (migrations not applied).");
            }
            catch (Exception ensureCreatedEx)
            {
                logger.LogError(ensureCreatedEx, "Failed to create database. Please check connection string and SQL Server status.");
                throw;
            }
        }
    }
}

