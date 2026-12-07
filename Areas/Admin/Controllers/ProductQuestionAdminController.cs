using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Messages;
using Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Factories;
using Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models;
using Nop.Plugin.Widgets.ProductQnA.Domain;
using Nop.Plugin.Widgets.ProductQnA.Services;
using Nop.Services.Catalog;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Services.Configuration;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Controllers
{
    /// <summary>
    /// Represents the product question admin controller
    /// </summary>
    [Area(AreaNames.Admin)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    public class ProductQuestionAdminController : BasePluginController
    {
        private readonly IProductQuestionService _productQuestionService;
        private readonly IProductQuestionModelFactory _productQuestionModelFactory;
        private readonly IProductService _productService;
        private readonly IPermissionService _permissionService;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly IEmailSender _emailSender;
        private readonly IEmailAccountService _emailAccountService;
        private readonly EmailAccountSettings _emailAccountSettings;
        private readonly ILogger _logger;
        private readonly ILanguageService _languageService;
        private readonly ISettingService _settingService;
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Ctor
        /// </summary>
        public ProductQuestionAdminController(IProductQuestionService productQuestionService,
            IProductQuestionModelFactory productQuestionModelFactory,
            IProductService productService,
            IPermissionService permissionService,
            IWorkContext workContext,
            ICustomerService customerService,
            IEmailSender emailSender,
            IEmailAccountService emailAccountService,
            EmailAccountSettings emailAccountSettings,
            ILogger logger,
            ILanguageService languageService,
            ISettingService settingService,
            INotificationService notificationService)
        {
            _productQuestionService = productQuestionService;
            _productQuestionModelFactory = productQuestionModelFactory;
            _productService = productService;
            _permissionService = permissionService;
            _workContext = workContext;
            _customerService = customerService;
            _emailSender = emailSender;
            _emailAccountService = emailAccountService;
            _emailAccountSettings = emailAccountSettings;
            _logger = logger;
            _languageService = languageService;
            _settingService = settingService;
            _notificationService = notificationService;
        }

        /// <summary>
        /// Configure action (GET)
        /// </summary>
        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var settings = await _settingService.LoadSettingAsync<ProductQnASettings>();

            var model = new ConfigurationModel
            {
                DisplayOnOverviewTop = settings.DisplayOnOverviewTop,
                DisplayOnAfterPictures = settings.DisplayOnAfterPictures,
                DisplayOnBottom = settings.DisplayOnBottom
            };

            return View("~/Plugins/Widgets.ProductQnA/Views/Configure.cshtml", model);
        }

        /// <summary>
        /// Configure action (POST)
        /// </summary>
        [HttpPost]
        [AuthorizeAdmin]
        [Area(AreaNames.Admin)]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            var settings = await _settingService.LoadSettingAsync<ProductQnASettings>();
            
            settings.DisplayOnOverviewTop = model.DisplayOnOverviewTop;
            settings.DisplayOnAfterPictures = model.DisplayOnAfterPictures;
            settings.DisplayOnBottom = model.DisplayOnBottom;

            await _settingService.SaveSettingAsync(settings);

            _notificationService.SuccessNotification("Ayarlar başarıyla güncellendi.");

            return RedirectToAction("Configure");
        }

        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        /// <summary>
        /// List action (GET)
        /// </summary>
        /// <returns>Result</returns>
        public virtual async Task<IActionResult> List()
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return AccessDeniedView();

            if (await _workContext.GetCurrentVendorAsync() != null)
                return RedirectToAction("List", "VendorProductQuestion");

            var model = await _productQuestionModelFactory
                .PrepareSearchModelAsync(new ProductQuestionSearchModel());

            return View("~/Plugins/Widgets.ProductQnA/Areas/Admin/Views/ProductQuestionAdmin/List.cshtml", model);
        }

        /// <summary>
        /// List action (POST)
        /// </summary>
        /// <returns>Result</returns>
        [HttpPost]
        public virtual async Task<IActionResult> List(ProductQuestionSearchModel searchModel)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return await AccessDeniedDataTablesJson();

            if (await _workContext.GetCurrentVendorAsync() != null)
                return await AccessDeniedDataTablesJson();

            var model = await _productQuestionModelFactory.PrepareListModelAsync(searchModel);

            return Json(model);
        }

        /// <summary>
        /// Approve action
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> Approve(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return Json(new { Result = false });

            if (await _workContext.GetCurrentVendorAsync() != null)
                return Json(new { Result = false });

            var question = await _productQuestionService.GetByIdAsync(id);
            if (question == null)
                return Json(new { Result = false });

            question.IsApproved = true;
            await _productQuestionService.UpdateQuestionAsync(question);

            return Json(new { Result = true });
        }

        /// <summary>
        /// Reject action
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> Reject(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return Json(new { Result = false });

            if (await _workContext.GetCurrentVendorAsync() != null)
                return Json(new { Result = false });

            var question = await _productQuestionService.GetByIdAsync(id);
            if (question == null)
                return Json(new { Result = false });

            await _productQuestionService.DeleteQuestionAsync(question);

            return Json(new { Result = true });
        }

        /// <summary>
        /// Answer action
        /// </summary>
        /// <returns>Result</returns>
        [HttpPost]
        public virtual async Task<IActionResult> Answer(int id, string answerText)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return Json(new { Result = false });

            if (await _workContext.GetCurrentVendorAsync() != null)
                return Json(new { Result = false });

            var question = await _productQuestionService.GetByIdAsync(id);
            if (question == null)
                return Json(new { Result = false });  

            var product = await _productService.GetProductByIdAsync(question.ProductId);
            if (product == null)
                return Json(new { Result = false });

            question.AnswerText = answerText;
            question.IsAnswered = !string.IsNullOrWhiteSpace(answerText);
            question.AnsweredOnUtc = question.IsAnswered ? DateTime.UtcNow : (DateTime?)null;
            question.IsApproved = true;

            await _productQuestionService.UpdateQuestionAsync(question);

            if (question.IsAnswered)
            {
                try
                {
                    var customer = await _customerService.GetCustomerByIdAsync(question.CustomerId);
                    if (customer != null && !string.IsNullOrWhiteSpace(customer.Email))
                    {
                        var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(_emailAccountSettings.DefaultEmailAccountId);
                        if (emailAccount == null)
                        {
                            var emailAccounts = await _emailAccountService.GetAllEmailAccountsAsync();
                            emailAccount = emailAccounts.FirstOrDefault();
                        }

                        if (emailAccount != null)
                        {
                            await _emailSender.SendEmailAsync(
                                emailAccount,
                                subject: $"Sorunuz yanıtlandı: {product.Name}",
                                body: $"Sorduğunuz soru yanıtlandı.<br><b>Soru:</b> {question.QuestionText}<br><b>Cevap:</b> {question.AnswerText}",
                                fromAddress: emailAccount.Email,
                                fromName: emailAccount.DisplayName,
                                toAddress: customer.Email,
                                toName: customer.Username ?? "Müşteri"
                            );
                        }
                    }
                }
                catch (Exception mailEx)
                {
                    await _logger.ErrorAsync("Widgets.ProductQnA: Cevap e-postası kuyruğa eklenemedi.", mailEx);
                }
            }

            return Json(new { Result = true });
        }

        /// <summary>
        /// Delete action
        /// </summary>
        /// <returns>Result</returns>
        [HttpPost]
        public virtual async Task<IActionResult> Delete(int id)
        {
            if (!await _permissionService.AuthorizeAsync(StandardPermissionProvider.ManageProductReviews))
                return await AccessDeniedDataTablesJson();

            if (await _workContext.GetCurrentVendorAsync() != null)
                return Json(new { Result = false });

            var question = await _productQuestionService.GetByIdAsync(id);
            if (question != null)
                await _productQuestionService.DeleteQuestionAsync(question);

            return Json(new { Result = true });
        }
    }
}