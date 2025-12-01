var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("gateway.json", optional: false, reloadOnChange: true);
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
var app = builder.Build();
app.MapReverseProxy();
app.Run();