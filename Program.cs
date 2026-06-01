using asp_net_api_key_demo.Extension;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddApiCors(builder.Configuration);

// Main application
var app = builder.Build();

// Middlewares
app.UseApiCors();

app.Run();