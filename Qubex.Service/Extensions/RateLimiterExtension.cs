using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace Qubex.Service.Extensions;

public static class RateLimiterExtension
{
    /* Why we use the rate limiting 
     - Preventing the Abuse, DDOS Attack, and Protecting Resource and Enhance Security
     - Ensure the fair use of API
    */
    
    /*
     * There are two ways to implement like global rate limiting and endpoint or page wise rate limiting
     * Global set to all endpoint and Named set to specific controller using  [EnableRateLimiting("")] attribute or disable [DisableRateLimiting]
     * we can apply to all controller with named :  endpoints.MapControllers().RequireRateLimiting("fixed");
     * We can apply rate limit on HttpContext values like Host, Path, API Key, Token, UserId, etc (Partition RateLimiter)
     * We can apply any rate limit algorithm with it is pros and cons
     */
    public static IServiceCollection UseGlobalRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // set the rate limit algorithm
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(partitionKey: httpContext.Request.Host.ToString(),
                    factory: partition => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = 10,
                        QueueLimit = 0,
                        Window = TimeSpan.FromSeconds(10)
                    }));
    
            // decide what happen when request rate-limited 
            // set the custom status code
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            // set the custom configuration
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.Headers.Append("Retry-After", TimeSpan.FromSeconds(10).ToString());

                await context.HttpContext.Response.WriteAsJsonAsync("Rate limiter exceeded. Please try again later.",
                    cancellationToken);

            };
        });
        return services;
    }

    public static IServiceCollection UseEndpointFixedRateLimiter(this IServiceCollection services)
    {
        services.AddRateLimiter(options => options
                .AddFixedWindowLimiter("fixed", fixOptions =>
                {
                    fixOptions.PermitLimit = 10;
                    fixOptions.QueueLimit = 0;
                    fixOptions.Window = TimeSpan.FromSeconds(10);
                    fixOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                })
                .OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.Headers.Append("Retry-After", TimeSpan.FromSeconds(10).ToString());

                await context.HttpContext.Response.WriteAsJsonAsync("Rate limiter exceeded. Please try again later.",
                    cancellationToken);

            }
        );
        
        
        return services;
    }
    
    public static IServiceCollection UseEndpointTokenRateLimiter(this IServiceCollection services)
    {
        services.AddRateLimiter(_ => _
            .AddTokenBucketLimiter(policyName: "token", options =>
            {
                options.TokenLimit = 10;
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 0;
                options.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
                options.TokensPerPeriod = 2;
                options.AutoReplenishment = true;
            })
        );
            
        
        return services;
    }
    
    public static IServiceCollection UseEndpointSlidingRateLimiter(this IServiceCollection services)
    {
        
        return services;
    }

    
    
}