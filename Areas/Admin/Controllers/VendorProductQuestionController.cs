using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Messages;
using Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Factories;
using Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models;
using Nop.Plugin.Widgets.ProductQnA.Services;
using Nop.Services.Catalog;
using Nop.Services.Directory;
using Nop.Services.Logging;
using Nop.Services.Messages;
using Nop.Services.Customers;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Controllers
{
    /// <summary>
    /// Represents the vendor product question controller
    /// </summary>
    [Area(AreaNames.Admin)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    public class VendorProductQuestionController : BasePluginController
    {
        private readonly IProductQuestionService _productQuestionService;
        private readonly IProductQuestionModelFactory _productQuestionModelFactory;
        private readonly IProductService _productService;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly IEmailSender _emailSender;
        private readonly IEmailAccountService _emailAccountService;
        private readonly EmailAccountSettings _emailAccountSettings;
        private readonly ILogger _logger;

        /// <summary>
        /// Ctor
        /// </summary>
        public VendorProductQuestionController(IProductQuestionService productQuestionService,
            IProductQuestionModelFactory productQuestionModelFactory,
            IProductService productService,
            IWorkContext workContext,
            ICustomerService customerService,
            IEmailSender emailSender,
            IEmailAccountService emailAccountService,
            EmailAccountSettings emailAccountSettings,
            ILogger logger)
        {
            _productQuestionService = productQuestionService;
            _productQuestionModelFactory = productQuestionModelFactory;
            _productService = productService;
            _workContext = workContext;
            _customerService = customerService;
            _emailSender = emailSender;
            _emailAccountService = emailAccountService;
            _emailAccountSettings = emailAccountSettings;
            _logger = logger;
        }

        /// <summary>
        /// Index action
        /// </summary>
        /// <returns>Result</returns>
        public virtual IActionResult Index()
        {
            return RedirectToAction("List");
        }

        /// <summary>
        /// List action GET
        /// </summary>
        /// <returns>Result</returns>
        public virtual async Task<IActionResult> List()
        {
            var vendor = await _workContext.GetCurrentVendorAsync();
            if (vendor == null)
                return AccessDeniedView();

            var model = await _productQuestionModelFactory
                .PrepareSearchModelAsync(new ProductQuestionSearchModel());

            return View("~/Plugins/Widgets.ProductQnA/Areas/Admin/Views/VendorProductQuestion/List.cshtml", model);
        }

        /// <summary>
        /// List action POST
        /// </summary>
        /// <returns>Result</returns>
        [HttpPost]
        public virtual async Task<IActionResult> List(ProductQuestionSearchModel searchModel)
        {
            var vendor = await _workContext.GetCurrentVendorAsync();
            if (vendor == null)
                return await AccessDeniedDataTablesJson();

            var model = await _productQuestionModelFactory.PrepareListModelAsync(searchModel);

            return Json(model);
        }

        // Vendor answers -> published directly (no second approval)
        /// <summary>
        /// Answer action
        /// </summary>
        /// <returns>Result</returns>
        [HttpPost]
        public virtual async Task<IActionResult> Answer(int id, string answerText)
        {
            var vendor = await _workContext.GetCurrentVendorAsync();
            if (vendor == null)
                return Json(new { Result = false, reason = "vendor null" });

            var question = await _productQuestionService.GetByIdAsync(id);
            if (question == null)
                return Json(new { Result = false, reason = "question null, id=" + id });
            if (!question.IsApproved)
                return Json(new { Result = false, reason = "not approved" });

            var product = await _productService.GetProductByIdAsync(question.ProductId);
            if (product == null)
                return Json(new { Result = false, reason = "product null" });
            if (product.VendorId != vendor.Id)
                return Json(new { Result = false, reason = "vendor mismatch: product=" + product.VendorId + " current=" + vendor.Id });

            question.AnswerText = answerText;
            question.IsAnswered = !string.IsNullOrWhiteSpace(answerText);
            question.AnsweredOnUtc = question.IsAnswered ? DateTime.UtcNow : (DateTime?)null;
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
    }
}