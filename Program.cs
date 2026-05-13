/*var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
*/

// =====================================================
// ASP.NET Minimal API - Random 4-Digit Number Generator
// =====================================================
// This is the entry point of the ASP.NET application.
// We're using the "Minimal API" style (introduced in .NET 6)
// which is the simplest way to write APIs in ASP.NET.


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Urls.Add($"http://0.0.0.0:{port}");


app.UseCors("AllowAll");

app.MapControllers();

app.Run();