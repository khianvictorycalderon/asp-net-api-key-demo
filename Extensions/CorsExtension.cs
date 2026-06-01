namespace asp_net_api_key_demo.Extension;

public static class CorsExtension
{
    public const string PolicyName = "ApiCors";

    public static IServiceCollection AddApiCors(
        this IServiceCollection services,
        IConfiguration config
    )
    {
        var origins = config
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? Array.Empty<string>(); // For backward compatibility

        services.AddCors(options =>
        {
           options.AddPolicy(PolicyName, policy =>
           {
              policy
                .WithOrigins(origins) 
                .WithMethods("POST", "GET")
                .AllowAnyHeader();
           });
        });

        return services;
    }

    public static IApplicationBuilder UseApiCors(
        this IApplicationBuilder app
    )
    {
        return app.UseCors(PolicyName);
    }
}