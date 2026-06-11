using Microsoft.EntityFrameworkCore;
using Serilog;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using EmployeeService.Infrastructure.Persistence;
using EmployeeService.Application.Employees.Handlers;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<EmployeeDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeDb")));

// MediatR, AutoMapper, FluentValidation
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateEmployeeHandler).Assembly));
builder.Services.AddAutoMapper(typeof(CreateEmployeeHandler).Assembly);
builder.Services.AddValidatorsFromAssemblyContaining<EmployeeService.Application.Employees.Validators.CreateEmployeeCommandValidator>();

// Infrastructure
builder.Services.AddScoped<EmployeeService.Infrastructure.Repositories.IUnitOfWork, EmployeeService.Infrastructure.Repositories.UnitOfWork>();
builder.Services.AddScoped<EmployeeService.Infrastructure.Repositories.IEmployeeRepository, EmployeeService.Infrastructure.Repositories.EmployeeRepository>();

// JWT (demo key)
var key = builder.Configuration["Jwt:Key"] ?? "employee_demo_key_change";
var issuer = builder.Configuration["Jwt:Issuer"] ?? "RiyaERP";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});

builder.Services.AddAuthorization();

builder.Services.AddHealthChecks();
builder.Services.AddSingleton<IRabbitMqPublisher>(_ => new RabbitMqPublisher(builder.Configuration["RabbitMq:Host"] ?? "rabbitmq"));
// Redis cache
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis") ?? "redis:6379";
    options.InstanceName = "EmployeeService_";
});

// Hangfire
builder.Services.AddHangfire(config => config.UseSqlServerStorage(builder.Configuration.GetConnectionString("HangfireDb") ?? "Server=mssql,1433;Database=HangfireDb;User Id=sa;Password=Your_password123;"));
builder.Services.AddHangfireServer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

// Hangfire dashboard (dev only)
if (app.Environment.IsDevelopment())
{
    app.MapHangfireDashboard();
}

// Ensure DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EmployeeDbContext>();
    db.Database.Migrate();

    if (!db.Employees.Any())
    {
        db.Employees.AddRange(new[] {
            new EmployeeService.Domain.Entities.Employee { FirstName = "John", LastName = "Doe", Role = "Manager", Branch = "Mumbai" },
            new EmployeeService.Domain.Entities.Employee { FirstName = "Jane", LastName = "Smith", Role = "Employee", Branch = "Pune" }
        });
        db.SaveChanges();
    }
}

// enqueue a sample background job
var background = app.Services.GetRequiredService<Hangfire.IBackgroundJobClient>();
background.Enqueue(() => Console.WriteLine("Sample background job executed"));

app.Run();

// Domain and persistence moved to respective projects/files
