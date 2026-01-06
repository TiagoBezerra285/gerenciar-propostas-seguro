using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PropostaService.Infrastructure.Data;

public class PropostaDbContextFactory : IDesignTimeDbContextFactory<PropostaDbContext>
{
    public PropostaDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<PropostaDbContext>();
        
        // Connection string padrão para design-time
        var connectionString = "Server=localhost;Database=PropostaServiceDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;";
        
        optionsBuilder.UseSqlServer(connectionString);

        return new PropostaDbContext(optionsBuilder.Options);
    }
}

