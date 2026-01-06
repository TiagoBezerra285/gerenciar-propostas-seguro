using Microsoft.EntityFrameworkCore;
using ContratacaoService.Application.Ports;
using ContratacaoService.Application.Services;
using ContratacaoService.Infrastructure.Clients;
using ContratacaoService.Infrastructure.Data;
using ContratacaoService.Infrastructure.Repositories;
using ContratacaoService.Domain.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=localhost;Database=ContratacaoServiceDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;";

builder.Services.AddDbContext<ContratacaoDbContext>(options =>
    options.UseSqlServer(connectionString));

// HTTP Client for PropostaService
builder.Services.AddHttpClient<IPropostaServiceClient, PropostaServiceHttpClient>(client =>
{
    var baseUrl = builder.Configuration["PropostaService:BaseUrl"] ?? "http://localhost:7001";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Dependency Injection
builder.Services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
builder.Services.AddScoped<IContratacaoService, ContratacaoServices>();

var app = builder.Build();

// Initialize database (migrations + seed data) before starting the app
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ContratacaoDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    DatabaseInitializer.Initialize(context, logger);
    ContratacaoDbSeeder.Seed(context);
}

// Configure the HTTP request pipeline.
// CORS must be before other middleware
app.UseCors("AllowAngular");

app.UseSwagger();
app.UseSwaggerUI();

// Only use HTTPS redirection in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

