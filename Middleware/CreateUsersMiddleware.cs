namespace asp_net_api_key_demo.Middleware;

public class CreateUsersMiddleware
{
    private readonly RequestDelegate _next;

    public CreateUsersMiddleware (RequestDelegate next)
    {
        _next = next;
    }

    private readonly HashSet<string> ValidApiKeys = new()
    {
        "Ae5",
        "Ys3",
        "Xt1"
    };

    public async Task InvokeAsync(HttpContext context)
    {

        var method = context.Request.Method;
        var path = context.Request.Path;

        // Only applies to /api/users and with POST method only!
        if (path.StartsWithSegments("/api/users") && HttpMethods.IsPost(method))
        {
            var apiKey = context.Request.Headers["ApiKey"].ToString();
            if (string.IsNullOrEmpty(apiKey) || !ValidApiKeys.Contains(apiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "Missing or invalid API Key!" });
                return; // Stops the entire pipeline
            }
        }

        await _next(context);
    }
}