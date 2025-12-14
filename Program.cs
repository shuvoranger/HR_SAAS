using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();
app.UseStaticFiles();

// Map default route to login page
app.MapGet("/", () => Results.Redirect("/html/login.html"));

app.MapControllers();
app.Run();
