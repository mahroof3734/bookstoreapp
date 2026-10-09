using AutoMapper;
using BookStoreApp.Api.Data;
using BookStoreApp.Api.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddAutoMapper(typeof(MapperConfig));

// Database Connection
var connString = builder.Configuration.GetConnectionString("BookStoreAppDbConnection");

builder.Services.AddDbContext<BookStoreDbContext>(options =>
    options.UseSqlServer(connString));

// Register Controllers
builder.Services.AddControllers();
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MapperConfig>();
});

// Swagger Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Serilog Configuration
builder.Host.UseSerilog((ctx, lc) =>
    lc.WriteTo.Console()
      .ReadFrom.Configuration(ctx.Configuration));

var app = builder.Build();

// Configure HTTP Request Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();