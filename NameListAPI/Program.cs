using Microsoft.EntityFrameworkCore;
using NameListAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddDbContext<NameListContext>(options =>
    options.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=NameListDba;Integrated Security=true;TrustServerCertificate=true;"));

builder.Services.AddScoped<INameRepository, NameRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS to allow frontend to communicate
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:7001", "http://localhost:5001")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Apply CORS
app.UseCors("AllowBlazor");

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// app.UseAuthorization();
app.MapControllers();

// Create database and tables on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NameListContext>();
    db.Database.EnsureCreated();
}

app.Run();
