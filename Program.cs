using System.Text.Json.Serialization;
using Granja.Infrastructure;
using Granja.Services;
using Granja.Web;
using Granja.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Granja")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'Granja'.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddServices();

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await app.PrepararBaseDeDatosAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

app.Run();
