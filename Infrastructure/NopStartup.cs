using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Factories;
using Nop.Plugin.Widgets.ProductQnA.Services;

namespace Nop.Plugin.Widgets.ProductQnA.Infrastructure
{
    public class NopStartup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IProductQuestionService, ProductQuestionService>();
            services.AddScoped<IProductQuestionModelFactory, ProductQuestionModelFactory>();
        }

        public void Configure(IApplicationBuilder application)
        {
        }

        public int Order => 15;
    }
}
