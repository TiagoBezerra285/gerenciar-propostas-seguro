using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ContratacaoService.Infrastructure.Data;

public class ContratacaoDbContextFactory : IDesignTimeDbContextFactory<ContratacaoDbContext>
{
    public ContratacaoDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ContratacaoDbContext>();
        
        // Connection string padrão para design-time
        var connectionString = "Server=localhost;Database=ContratacaoServiceDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;";
        
        optionsBuilder.UseSqlServer(connectionString);

        return new ContratacaoDbContext(optionsBuilder.Options);
    }
}

