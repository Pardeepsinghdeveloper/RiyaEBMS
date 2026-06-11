using FluentValidation;
using Microsoft.EntityFrameworkCore;
using RiyaEBMS.DTO;
using RiyaEBMS.Repos.Entity;
using RiyaEBMS.Repos.Contexts;
using RiyaEBMS.Repos.IContracts;
using RiyaEBMS.Repos.Office;
using RiyaEBMS.Repos.Organization;
using RiyaEBMS.Repos.Validators.Entity;
using RiyaEBMS.Repos.Validators.Office;
using Scalar.AspNetCore;

namespace RiyaEBMS;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();

        // Register DbContexts using PostgreSQL. Set connection string in appsettings.json under "ConnectionStrings:DefaultConnection"
        services.AddDbContext<OrganizationDbContext>(options =>
            options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection")));

        services.AddDbContext<OfficeDbContext>(options =>
            options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection")));

        services.AddDbContext<EntityDbContext>(options =>
            options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection")));

        services.AddControllers();
        services.AddOpenApi();
        // Repository and service registration
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IOfficeRepository, OfficeRepository>();
        services.AddScoped<IOfficeService, OfficeService>();
        services.AddScoped<IEntityRepository, EntityRepository>();
        services.AddScoped<IEntityService, EntityService>();

        // FluentValidation validators for Office request models
        services.AddScoped<IValidator<DTO.ERP.CreateOfficeRequestDto>, CreateOfficeRequestDtoValidator>();
        services.AddScoped<IValidator<DTO.ERP.UpdateOfficeRequestDto>, UpdateOfficeRequestDtoValidator>();

        // FluentValidation validators for Entity request models
        services.AddScoped<IValidator<CreateEntityRequestDto>, CreateEntityRequestDtoValidator>();
        services.AddScoped<IValidator<UpdateEntityRequestDto>, UpdateEntityRequestDtoValidator>();
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapOpenApi();
            endpoints.MapScalarApiReference();
            endpoints.MapGet("/", async context =>
            {
                await context.Response.WriteAsync("Welcome to running ASP.NET Core on AWS Lambda");
            });
        });
    }
}

