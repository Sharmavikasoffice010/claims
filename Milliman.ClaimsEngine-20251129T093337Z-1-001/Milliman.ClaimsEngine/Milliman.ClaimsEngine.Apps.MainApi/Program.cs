using AutoMapper;
using Azure.Messaging.ServiceBus;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Milliman.ClaimsEngine.Application.DTOs.ClaimRequest;
using Milliman.ClaimsEngine.Application.Interfaces;
using Milliman.ClaimsEngine.Application.Mappings;
using Milliman.ClaimsEngine.Application.Services;
using Milliman.ClaimsEngine.Application.Validation;
using Milliman.ClaimsEngine.Infrastructure.Persistence;
using Milliman.ClaimsEngine.Infrastructure.Repositories;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Define CORS policy to allow React Vite dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        opts.JsonSerializerOptions.MaxDepth = 64;
        opts.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    })
    .AddFluentValidation();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrEmpty(connectionString))
{
    throw new ArgumentNullException(nameof(connectionString), "The connection string cannot be null or empty.");
}

//builder.Services.AddDbContext<ClaimsDbContext>(options =>
//{
//    options.UseSqlServer(connectionString)
//           .EnableSensitiveDataLogging()
//           .EnableDetailedErrors();
//}, ServiceLifetime.Singleton);

builder.Services.AddDbContext<ClaimsDbContext>(options =>
{
    options.UseSqlServer(connectionString)
           .EnableSensitiveDataLogging()
           .EnableDetailedErrors();
});


builder.Services.AddInfrastructureRepositories();

builder.Services.AddScoped<IValidator<ClaimRequest>, ClaimRequestValidator>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IClaimService, ClaimService>();
builder.Services.AddScoped<IProviderService, ProviderService>();
builder.Services.AddScoped<IMemberVerificationService, MemberVerificationService>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<ITariffService, TariffService>();

builder.Services.AddScoped<INcciRuleRepository, NcciRuleRepository>();
builder.Services.AddScoped<INcciRuleService, NcciRuleService>();

builder.Services.AddScoped<IClaimsRefRepository, ClaimsRefRepository>();
builder.Services.AddScoped<IClaimsRefService, ClaimsRefService>();
builder.Services.AddScoped<IRuleListRepository, RuleListRepository>();
builder.Services.AddScoped<IRuleListService, RuleListService>();

//procedure_master service
builder.Services.AddScoped<IProcedureMasterRepository, ProcedureMasterRepository>();
builder.Services.AddScoped<IProcedureMasterService, ProcedureMasterService>();
//end 

//diagnossis_master
builder.Services.AddScoped<IDiagnosisMasterRepository, DiagnosisMasterRepository>();
builder.Services.AddScoped<IDiagnosisMasterService, DiagnosisMasterService>();

//

builder.Services.AddCors();


builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperProfile>());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable CORS here
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
