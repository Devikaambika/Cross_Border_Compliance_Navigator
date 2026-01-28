using ComplianceNavigator.Api.Agents;
using ComplianceNavigator.Api.Data;
using ComplianceNavigator.Api.Models;
using ComplianceNavigator.Api.Services;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ComplianceDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddScoped<ComplianceService>();

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHostedService<ComplianceBackgroundService>();

builder.Services.AddScoped<NotificationService>();
builder.Services.AddHostedService<RuleSyncAgent>();
builder.Services.AddScoped<ComplianceService>();
builder.Services.AddScoped<ComplianceAgent>();
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowReact");
app.UseAuthorization();
app.MapControllers();
app.Run();
