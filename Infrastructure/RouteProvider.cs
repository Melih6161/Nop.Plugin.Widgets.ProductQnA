using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Widgets.ProductQnA.Infrastructure
{
    public class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            endpointRouteBuilder.MapControllerRoute(
                name: "ProductQnA.Admin",
                pattern: "Admin/ProductQuestionAdmin/{action}/{id?}",
                defaults: new { controller = "ProductQuestionAdmin", area = AreaNames.Admin });

            endpointRouteBuilder.MapControllerRoute(
                name: "ProductQnA.Vendor",
                pattern: "Admin/VendorProductQuestion/{action}/{id?}",
                defaults: new { controller = "VendorProductQuestion", area = AreaNames.Admin });
        }

        public int Priority => 100;
    }
}