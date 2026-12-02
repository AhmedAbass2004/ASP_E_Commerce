using System.Text;
using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace E_Commerce.API.Attributes
{
    public class CacheAttribute : ActionFilterAttribute
    {
        private readonly int _ttl;

        public CacheAttribute(int ttl = 60)
        {
            _ttl = ttl;
        }

        public override async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next
        )
        {
            var cacheService =
                context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            var cacheKey = GetCacheKey(context.HttpContext.Request);
            var cachedData = await cacheService.GetCachedDataAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedData))
            {
                context.Result = new ContentResult
                {
                    Content = cachedData,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK,
                };
                return;
            }

            var executedContext = await next();
            var response = executedContext.Result;
            if (response is OkObjectResult { Value: not null } ok)
            {
                var data = ok.Value;
                await cacheService.StoreCachedDataAsync(cacheKey, data, TimeSpan.FromSeconds(60));
            }
        }

        private static string GetCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);

            if (request.Query.Any())
            {
                var queryParams = request
                    .Query.OrderBy(q => q.Key)
                    .Select(q => $"{q.Key}={q.Value}");
                key.Append("?");
                key.Append(string.Join("&", queryParams));
            }

            return key.ToString();
        }
    }
}
