// Program.cs
using Microsoft.EntityFrameworkCore;
using LivestockManagement.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework and Database Context
// Внимание: ConnectionString временно захардкожен для демонстрации.
// В продакшене используйте безопасное хранение (User Secrets, Azure Key Vault и т.д.).
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") ?? // Используем ConnectionString из appsettings.json
                         "Server=(localdb)\\mssqllocaldb;Database=LivestockManagementDb;Trusted_Connection=true;MultipleActiveResultSets=true")); // Резервный вариант

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();