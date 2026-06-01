namespace asp_net_api_key_demo.Middleware;

public class CreateUsersMiddleware
{
    private readonly RequestDelegate _next;

    public CreateUsersMiddleware (RequestDelegate next)
    {
        _next = next;
    }
}