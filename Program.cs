using MilkKhata.API.Data;
using MilkKhata.API.Extensions;
using MilkKhata.API.Middleware;
using MilkKhata.API.Validators;
using Microsoft.EntityFrameworkCore;
using Serilog;
using FluentValidation;
using FluentValidation.AspNetCore;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting MilkKhata API...");
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, lc) => lc
        .ReadFrom.Configuration(ctx.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/milkkhata-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14));

    builder.Services.AddControllers()
        .AddJsonOptions(o =>
        {
            o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            o.JsonSerializerOptions.DefaultIgnoreCondition =
                System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });

    builder.Services.AddFluentValidationAutoValidation()
        .AddFluentValidationClientsideAdapters();
    builder.Services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

    builder.Services.AddDatabase(builder.Configuration);
    builder.Services.AddJwtAuthentication(builder.Configuration);
    builder.Services.AddSwaggerDocs();
    builder.Services.AddCorsPolicy(builder.Configuration);
    builder.Services.AddRepositories();
    builder.Services.AddApplicationServices();
    builder.Services.AddHttpContextAccessor();
   // builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>("database");
  builder.Services.AddHealthChecks();
Console.WriteLine("=================================");
Console.WriteLine("CONNECTION STRING:");
Console.WriteLine(builder.Configuration.GetConnectionString("DefaultConnection"));
Console.WriteLine("=================================");
Console.WriteLine("JWT KEY:");
Console.WriteLine(builder.Configuration["Jwt:Key"]);
Console.WriteLine("JWT ISSUER:");
Console.WriteLine(builder.Configuration["Jwt:Issuer"]);
Console.WriteLine("JWT AUDIENCE:");
Console.WriteLine(builder.Configuration["Jwt:Audience"]);
Console.WriteLine("=================================");

var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        await db.Database.MigrateAsync();
        if (app.Environment.IsDevelopment())
            await DatabaseSeeder.SeedAsync(db, logger);
    }

    app.UseExceptionHandling();
    app.UseRequestLogging();

    if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("App:EnableSwagger"))
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "MilkKhata API v1");
            c.RoutePrefix = string.Empty;
            c.DocumentTitle = "MilkKhata API";
            c.DisplayRequestDuration();
        });
    }

    app.UseHttpsRedirection();
    app.UseCors("MilkKhataPolicy");
    app.UseSerilogRequestLogging();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthChecks("/health");
    app.MapGet("/", () => new { name = "MilkKhata API", version = "1.0.0", status = "running", docs = "/swagger" });

    await app.RunAsync();
}
catch (Exception ex) { Log.Fatal(ex, "Application failed to start."); throw; }
finally { Log.CloseAndFlush(); }
