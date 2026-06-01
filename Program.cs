using asp_net_api_key_demo.Extension;
using asp_net_api_key_demo.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddApiCors(builder.Configuration);
builder.Services.AddControllers();

// Main application
var app = builder.Build();

// Middlewares
app.UseApiCors();
app.UseMiddleware<CreateUsersMiddleware>();
app.MapControllers();

app.Run();