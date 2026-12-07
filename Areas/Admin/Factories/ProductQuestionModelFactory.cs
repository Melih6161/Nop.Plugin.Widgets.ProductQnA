using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models;
using Nop.Plugin.Widgets.ProductQnA.Services;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Web.Framework.Models.Extensions;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the product question model factory
    /// </summary>
    public class ProductQuestionModelFactory : IProductQuestionModelFactory
    {
        #region Fields

        private readonly IProductQuestionService _productQuestionService;
        private readonly IProductService _productService;
        private readonly ICustomerService _customerService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly ILocalizationService _localizationService;
        private readonly IWorkContext _workContext;

        #endregion

        #region Ctor

        /// <summary>
        /// Initializes a new instance of the ProductQuestionModelFactory class
        /// </summary>
        public ProductQuestionModelFactory(IProductQuestionService productQuestionService,
            IProductService productService,
            ICustomerService customerService,
            IDateTimeHelper dateTimeHelper,
            ILocalizationService localizationService,
            IWorkContext workContext)
        {
            _productQuestionService = productQuestionService;
            _productService = productService;
            _customerService = customerService;
            _dateTimeHelper = dateTimeHelper;
            _localizationService = localizationService;
            _workContext = workContext;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Prepare search model for product question
        /// </summary>
        public virtual async Task<ProductQuestionSearchModel> PrepareSearchModelAsync(ProductQuestionSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            var all = await _localizationService.GetResourceAsync("Widgets.ProductQnA.Admin.List.Options.All");

            searchModel.AvailableApprovedOptions.Add(new SelectListItem { Text = all, Value = "0" });
            searchModel.AvailableApprovedOptions.Add(new SelectListItem
            {
                Text = await _localizationService.GetResourceAsync("Widgets.ProductQnA.Admin.List.Options.ApprovedOnly"),
                Value = "1"
            });
            searchModel.AvailableApprovedOptions.Add(new SelectListItem
            {
                Text = await _localizationService.GetResourceAsync("Widgets.ProductQnA.Admin.List.Options.UnapprovedOnly"),
                Value = "2"
            });

            searchModel.AvailableAnsweredOptions.Add(new SelectListItem { Text = all, Value = "0" });
            searchModel.AvailableAnsweredOptions.Add(new SelectListItem
            {
                Text = await _localizationService.GetResourceAsync("Widgets.ProductQnA.Admin.List.Options.AnsweredOnly"),
                Value = "1"
            });
            searchModel.AvailableAnsweredOptions.Add(new SelectListItem
            {
                Text = await _localizationService.GetResourceAsync("Widgets.ProductQnA.Admin.List.Options.UnansweredOnly"),
                Value = "2"
            });

            searchModel.SetGridPageSize();

            return searchModel;
        }

        /// <summary>
        /// Prepare list model for product question
        /// </summary>
        public virtual async Task<ProductQuestionListModel> PrepareListModelAsync(ProductQuestionSearchModel searchModel)
        {
            if (searchModel == null)
                throw new ArgumentNullException(nameof(searchModel));

            bool? isApproved = searchModel.SearchApprovedId == 0 ? null : searchModel.SearchApprovedId == 1 ? true : false;
            bool? isAnswered = searchModel.SearchAnsweredId == 0 ? null : searchModel.SearchAnsweredId == 1 ? true : false;

            // Satici girisi varsa: sadece kendi urunleri + sadece onayli sorular
            var vendor = await _workContext.GetCurrentVendorAsync();
            var vendorId = vendor?.Id ?? 0;
            if (vendorId > 0)
                isApproved = true;

            var createdOnFrom = searchModel.CreatedOnFrom.HasValue
                ? (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.CreatedOnFrom.Value,
                    await _dateTimeHelper.GetCurrentTimeZoneAsync())
                : null;

            var createdOnTo = searchModel.CreatedOnTo.HasValue
                ? (DateTime?)_dateTimeHelper.ConvertToUtcTime(searchModel.CreatedOnTo.Value.AddDays(1),
                    await _dateTimeHelper.GetCurrentTimeZoneAsync())
                : null;

            var questions = await _productQuestionService.GetAllQuestionsAsync(
                pageIndex: searchModel.Page - 1,
                pageSize: searchModel.PageSize,
                isApproved: isApproved,
                isAnswered: isAnswered,
                searchText: searchModel.SearchText,
                createdOnFrom: createdOnFrom,
                createdOnTo: createdOnTo,
                vendorId: vendorId);

            var model = await new ProductQuestionListModel().PrepareToGridAsync(searchModel, questions, () =>
            {
                return questions.SelectAwait(async q =>
                {
                    var m = new ProductQuestionModel
                    {
                        Id = q.Id,
                        ProductId = q.ProductId,
                        CustomerId = q.CustomerId,
                        QuestionText = q.QuestionText,
                        AnswerText = q.AnswerText,
                        IsApproved = q.IsApproved,
                        IsAnswered = q.IsAnswered,
                        CreatedOn = await _dateTimeHelper.ConvertToUserTimeAsync(q.CreatedOnUtc, DateTimeKind.Utc)
                    };

                    m.ProductName = (await _productService.GetProductByIdAsync(q.ProductId))?.Name;

                    var customer = await _customerService.GetCustomerByIdAsync(q.CustomerId);
                    m.CustomerInfo = customer != null && await _customerService.IsRegisteredAsync(customer)
                        ? customer.Email
                        : "Misafir";

                    return m;
                });
            });

            return model;
        }

        #endregion
    }
}