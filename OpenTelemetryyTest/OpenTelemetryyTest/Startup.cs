namespace OpenTelemetryyTest;
using OpenTelemetry.Trace;
using OpenTelemetry.Resources;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();

        services.AddOpenTelemetry()
            .WithTracing(builder =>
            {
                builder
                    .SetResourceBuilder(
                        ResourceBuilder.CreateDefault()
                            .AddService("OpenTelemetryyTest"))
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddConsoleExporter() // for testing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddOtlpExporter();
            });
    }


    //public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    //{
    //    if (env.IsDevelopment())
    //    {
    //        app.UseDeveloperExceptionPage();
    //    }

    //    app.UseHttpsRedirection();

    //    app.UseRouting();

    //    app.UseAuthorization();

    //    app.UseEndpoints(endpoints =>
    //    {
    //        endpoints.MapControllers();
    //        endpoints.MapGet("/", async context =>
    //        {
    //            await context.Response.WriteAsync("Welcome to running ASP.NET Core on AWS Lambda");
    //        });
    //    });
    //}
}