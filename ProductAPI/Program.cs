using Microsoft.EntityFrameworkCore;
using ProductAPI.Data;

using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Configure Entity Framework with PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    //Tạo đường dẫn tải file JSON (Mặc định là /openapi/v1.json)
    app.MapOpenApi();

    //Tạo trang giao diện người dùng để xem tài liệu API (Mặc định là /openapi)
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

