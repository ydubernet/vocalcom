using OrdersManager.Repositories;
using OrdersManager.Application.Services;
using OrdersManager.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configure logging to use log4net
builder.Logging.ClearProviders();
builder.Logging.AddLog4Net("log4net.config");

// Use System.Text.Json (default) for controllers and configure global JSON options
builder.Services.AddControllers().AddJsonOptions(opts =>
{
    var o = opts.JsonSerializerOptions;
    o.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    o.PropertyNameCaseInsensitive = true;
    o.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    o.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    o.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    o.WriteIndented = false;
});
builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
builder.Services.AddScoped<IOrdersService, OrdersService>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors();
app.MapControllers();

app.Run();