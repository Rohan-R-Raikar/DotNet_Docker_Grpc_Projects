using System.Runtime.InteropServices;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => $"Hello Rohan From Docker at XDTPL {RuntimeInformation.OSDescription} on  {RuntimeInformation.OSDescription}");

app.Run();
