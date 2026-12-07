using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Plugin.Widgets.ProductQnA.Services;
using Nop.Plugin.Widgets.ProductQnA.Domain;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Logging;
using Nop.Services.Vendors;
using Nop.Web.Framework.Components;
using Nop.Data;
using Nop.Plugin.Widgets.ProductQnA.Components.Models;
using Nop.Web.Framework.Infrastructure; 

namespace Nop.Plugin.Widgets.ProductQnA.Components
{
    /// <summary>
    /// Represents the product Q&A view component
    /// </summary>
    [ViewComponent(Name = "ProductQnA")]
    public class ProductQnAViewComponent : NopViewComponent
    {
        #region Fields

        private readonly IProductQuestionService _productQuestionService;
        private readonly IRepository<Product> _productRepository;
        private readonly IVendorService _vendorService;
        private readonly IStoreContext _storeContext;
        private readonly ISettingService _settingService;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        /// <summary>
        /// Initializes a new instance of the ProductQnAViewComponent class
        /// </summary>
        public ProductQnAViewComponent(IProductQuestionService productQuestionService,
            IRepository<Product> productRepository,
            IVendorService vendorService,
            IStoreContext storeContext,
            ISettingService settingService,
            ILogger logger)
        {
            _productQuestionService = productQuestionService;
            _productRepository = productRepository;
            _vendorService = vendorService;
            _storeContext = storeContext;
            _settingService = settingService;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invoke view component to get result
        /// </summary>
        public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object additionalData)
        {
            
            var settings = await _settingService.LoadSettingAsync<ProductQnASettings>();

            bool showWidget = widgetZone switch
            {
                var z when z == PublicWidgetZones.ProductDetailsOverviewTop => settings.DisplayOnOverviewTop,
                var z when z == PublicWidgetZones.ProductDetailsAfterPictures => settings.DisplayOnAfterPictures,
                var z when z == PublicWidgetZones.ProductDetailsBottom => settings.DisplayOnBottom,
               
                _ => false
            };

            if (!showWidget)
            {
                return Content(string.Empty);
            }

            int productId = 0;

            if (additionalData != null && additionalData.GetType().GetProperty("Id") != null)
            {
                var idProperty = additionalData.GetType().GetProperty("Id");
                var value = idProperty?.GetValue(additionalData, null);
                if (value is int id) productId = id;
            }
            else if (additionalData is int idValue)
            {
                productId = idValue;
            }

            if (productId == 0 && RouteData.Values.TryGetValue("productId", out var routeProductId))
            {
                int.TryParse(routeProductId?.ToString(), out productId);
            }

            if (productId == 0)
                return Content(string.Empty);

            string orderBy = HttpContext.Request.Query["orderBy"].ToString();
            if (string.IsNullOrEmpty(orderBy))
            {
                orderBy = "recommended";
            }

            var model = new ProductQnAModel 
            { 
                ProductId = productId,
                SortOrder = orderBy 
            };

            try
            {
                var store = await _storeContext.GetCurrentStoreAsync();

                string vendorName = "Satıcı";
                var product = await _productRepository.GetByIdAsync(productId);
                if (product != null && product.VendorId > 0)
                {
                    var vendor = await _vendorService.GetVendorByIdAsync(product.VendorId);
                    if (vendor != null && !string.IsNullOrWhiteSpace(vendor.Name))
                    {
                        vendorName = vendor.Name;
                    }
                }

                var questions = await _productQuestionService.GetApprovedQuestionsByProductIdAsync(productId, store.Id);

                questions = orderBy switch
                {
                    "newest" => questions.OrderByDescending(q => q.CreatedOnUtc).ToList(),
                    "oldest" => questions.OrderBy(q => q.CreatedOnUtc).ToList(),
                    _ => questions.OrderByDescending(q => q.Id).ToList()
                };

                model.Questions = questions?.Select(q => new ProductQnAItemModel
                {
                    Id = q.Id,
                    QuestionText = q.QuestionText,
                    AnswerText = q.AnswerText,
                    CreatedOn = q.CreatedOnUtc,
                    AnsweredOnUtc = q.AnsweredOnUtc,
                    AnsweredBy = vendorName
                }).ToList() ?? new List<ProductQnAItemModel>();

                model.QuestionCount = await _productQuestionService
                    .GetApprovedQuestionCountByProductIdAsync(productId, store.Id);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Widgets.ProductQnA: urun {productId} icin sorular yuklenemedi.", ex);
                model.Questions = new List<ProductQnAItemModel>();
                model.QuestionCount = 0;
            }

            return View("~/Plugins/Widgets.ProductQnA/Views/ProductQnA/Default.cshtml", model);
        }

        #endregion
    }
}