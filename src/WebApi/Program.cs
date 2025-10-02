using Framna.Application;
using Framna.Infrastructure;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
        .MinimumLevel.Information()
        .Enrich.FromLogContext()
        .WriteTo.File(
            path: @"Logs/log-.txt",
            fileSizeLimitBytes: 1_000_000,
            flushToDiskInterval: TimeSpan.FromSeconds(5),
            shared: true,
            rollingInterval: RollingInterval.Day,
            rollOnFileSizeLimit: true,
            restrictedToMinimumLevel: LogEventLevel.Information)
        .CreateLogger();

builder.Host.UseSerilog();

// Code change, cors not acting properly if not inserted like this for some reason.
var corsSettings = builder.Configuration.GetSection("Cors");
var corsOrigins = corsSettings.GetSection("AllowedOrigins").Get<string[]>()!; // ! = treated as string[] rather nullable string[]
var corsMethods = corsSettings.GetSection("AllowedMethods").Get<string[]>()!;
var corsHeaders = corsSettings.GetSection("AllowedHeaders").Get<string[]>()!;
var corsAllowedCredentials = corsSettings.GetValue<bool>("AllowedCredentials");

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsPolicy", policy =>
    {
        policy
            .WithOrigins(corsOrigins)
            .WithMethods(corsMethods)
            .WithHeaders(corsHeaders);

        if (corsAllowedCredentials)
        {
            policy.AllowCredentials();
        }
        else
        {
            policy.DisallowCredentials();
        }
    });
});

// TODO: Add RateLimiter

// Add services to the container.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("CorsPolicy");

app.UseAuthorization();

app.MapControllers();

try
{
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application died");
}
finally
{
    Log.CloseAndFlush();
}
