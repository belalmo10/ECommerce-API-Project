using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes
{
    public class RadisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _radisDuration;

        public RadisCacheAttribute(int radisDuration = 60)
        {
            _radisDuration = radisDuration;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context , ActionExecutionDelegate next)
        {
            // Get Cache Service From Container (Manually)
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            var data = await cacheService.GetDataAsync(cacheKey);

            // If Data Exists In Cache => Get Data From Cache + Skip Endpoint
            if ( !string.IsNullOrEmpty(data) )
            {
                context.Result = new ContentResult
                {
                    Content = data ,
                    ContentType = "application/json" ,
                    StatusCode = StatusCodes.Status200OK ,
                };
                return;
            }


            // If Data Not Exists In Cache => Call Endpoint + Store Result In Cache If Result Is 200Ok + Data 
            var executedContext = await next.Invoke();
            if ( executedContext.Result is OkObjectResult { Value: not null } ok )
            {
                await cacheService.SetDataAsync(cacheKey , ok.Value , TimeSpan.FromSeconds(_radisDuration));
            }
        }

        private static string CreateCacheKey(HttpRequest request) // pass httpRequest To Get Path Of Request
        {
            var key = new StringBuilder();
            key.Append(request.Path);   // Get Path
            // Check If Path Contain QueryParam 
            if ( request.Query.Any() )
            {
                key.Append('?');
                foreach ( var (k , v) in request.Query.OrderBy(c => c.Key) )  // Loop In Each Query Param To Get Key And Value Of Each Other And Order By Key To Prevent Duplicate On Caching
                {
                    key.Append(k).Append('=').Append(v).Append('&');
                }
            }
            return key.ToString();
        }
    }
}
