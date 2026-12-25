using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Lab2.DataAccess.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<CarDbContext>();
builder.Services.AddScoped<IOwnerRepository, OwnerRepositoryService>();

var app = builder.Build();
app.MapControllers();
app.Run();
