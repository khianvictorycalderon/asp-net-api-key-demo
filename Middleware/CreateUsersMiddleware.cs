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

        await _next(context);
    }
}