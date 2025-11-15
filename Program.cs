// Program.cs
using Microsoft.EntityFrameworkCore;
using BookManagementAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Entity Framework Core with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // Enable Swagger UI for API testing and documentation in development
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();    // Redirect HTTP requests to HTTPS
app.UseAuthorization();       // Enable authorization middleware
app.MapControllers();         // Map attribute-routed API controllers

app.Run();