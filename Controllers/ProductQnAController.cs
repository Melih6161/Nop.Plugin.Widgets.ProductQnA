using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Messages;
using Nop.Core.Infrastructure;
using Nop.Plugin.Widgets.ProductQnA.Domain;
using Nop.Plugin.Widgets.ProductQnA.Controllers.Models;
using Nop.Plugin.Widgets.ProductQnA.Services;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Messages;

namespace Nop.Plugin.Widgets.ProductQnA.Controllers
{
    /// <summary>
    /// Represents the product Q&A controller for public operations
    /// </summary>
    public class ProductQnAController : Controller
    {
        #region Fields
        private readonly IProductQuestionService _productQuestionService;
        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly ILocalizationService _localizationService;
        private readonly ILogger _logger;
        private readonly IQueuedEmailService _queuedEmailService;
        private readonly IEmailAccountService _emailAccountService;
        private readonly EmailAccountSettings _emailAccountSettings;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly INopFileProvider _fileProvider;

        #endregion

        /// <summary>
        /// Initializes a new instance of the ProductQnAController class
        /// </summary>
        public ProductQnAController(IProductQuestionService productQuestionService,

        #region Ctor
            ICustomerService customerService,
            IWorkContext workContext,
            IStoreContext storeContext,
            ILocalizationService localizationService,
            ILogger logger,
            IQueuedEmailService queuedEmailService,
            IEmailAccountService emailAccountService,
            EmailAccountSettings emailAccountSettings,
            IWebHostEnvironment webHostEnvironment,
            INopFileProvider fileProvider)
        {
            _productQuestionService = productQuestionService;
            _customerService = customerService;
            _workContext = workContext;
            _storeContext = storeContext;
            _localizationService = localizationService;
            _logger = logger;
            _queuedEmailService = queuedEmailService;
            _emailAccountService = emailAccountService;
            _emailAccountSettings = emailAccountSettings;
            _webHostEnvironment = webHostEnvironment;
            _fileProvider = fileProvider;
        }
        #endregion

        /// <summary>
        /// Asks a new product question
        /// </summary>
        [HttpPost]
        [IgnoreAntiforgeryToken]

        #region Methods
        public async Task<IActionResult> Ask([FromBody] AskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.QuestionText) || request.ProductId <= 0)
                return Json(new
                {
                    success = false,
                    message = await _localizationService.GetResourceAsync("Widgets.ProductQnA.Public.InvalidRequest")
                });

            // Argo / küfür kontrolü ve Red Maili Kuyruğa Ekleme
            if (ContainsProfanity(request.QuestionText))
            {
                try
                {
                    var customer = await _workContext.GetCurrentCustomerAsync();
                    if (customer != null && !await _customerService.IsGuestAsync(customer) && !string.IsNullOrEmpty(customer.Email))
                    {
                        var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(_emailAccountSettings.DefaultEmailAccountId);
                        if (emailAccount == null)
                        {
                            var emailAccounts = await _emailAccountService.GetAllEmailAccountsAsync();
                            emailAccount = emailAccounts.FirstOrDefault();
                        }

                        if (emailAccount != null)
                        {
                            string displayName = !string.IsNullOrEmpty(customer.Username) ? customer.Username : customer.Email;
                            string redSebebi = "Topluluk kurallarımıza aykırı argo ifadeler içermesi";

                            await _queuedEmailService.InsertQueuedEmailAsync(new QueuedEmail
                            {
                                From = emailAccount.Email,
                                FromName = emailAccount.DisplayName,
                                To = customer.Email,
                                ToName = displayName,
                                Subject = "Ürün Soru Gönderiminiz Hakkında Bilgilendirme",
                                Body = $"Sayın {displayName},<br><br>Sorunuz: \"{request.QuestionText}\", reddedilmiştir.<br><br>Red Sebebi: \"{redSebebi}\"<br><br>Kurallara uygun bir şekilde sorunuzu yeniden düzenleyip ürün detay sayfasındaki soru alanından tekrar gönderebilirsiniz.<br><br>İyi alışverişler dileriz.",
                                CreatedOnUtc = DateTime.UtcNow,
                                EmailAccountId = emailAccount.Id
                            });
                        }
                    }
                }
                catch (Exception mailEx)
                {
                    await _logger.ErrorAsync("Widgets.ProductQnA: Red e-postası kuyruğa eklenemedi.", mailEx);
                }

                return Json(new
                {
                    success = false,
                    message = "Sorunuz uygunsuz ifadeler içerdiği için gönderilemedi ve tarafınıza bilgilendirme e-postası iletildi."
                });
            }

            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (customer == null || await _customerService.IsGuestAsync(customer))
                {
                    return Json(new
                    {
                        success = false,
                        message = await _localizationService.GetResourceAsync("Widgets.ProductQnA.Public.AskRequest")
                    });
                }

                var store = await _storeContext.GetCurrentStoreAsync();

                var question = new ProductQuestion
                {
                    ProductId = request.ProductId,
                    CustomerId = customer.Id,
                    StoreId = store.Id,
                    QuestionText = request.QuestionText.Trim(),
                    IsApproved = false,
                    IsAnswered = false,
                    CreatedOnUtc = DateTime.UtcNow
                };

                await _productQuestionService.InsertQuestionAsync(question);

                try
                {
                    var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(_emailAccountSettings.DefaultEmailAccountId);
                    if (emailAccount == null)
                    {
                        var emailAccounts = await _emailAccountService.GetAllEmailAccountsAsync();
                        emailAccount = emailAccounts.FirstOrDefault();
                    }

                    if (emailAccount != null)
                    {
                        await _queuedEmailService.InsertQueuedEmailAsync(new QueuedEmail
                        {
                            From = emailAccount.Email,
                            FromName = emailAccount.DisplayName,
                            To = emailAccount.Email,
                            ToName = "Admin",
                            Subject = "Urununuze yeni bir soru soruldu",
                            Body = $"Ürün ID: {request.ProductId} için yeni bir soru soruldu.<br>Soru: {request.QuestionText}<br>Kullanıcı: {customer.Email}",
                            CreatedOnUtc = DateTime.UtcNow,
                            EmailAccountId = emailAccount.Id
                        });
                    }
                }
                catch (Exception mailEx)
                {
                    await _logger.ErrorAsync("Widgets.ProductQnA: Soru e-postası kuyruğa eklenemedi.", mailEx);
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("Widgets.ProductQnA: soru kaydedilemedi.", ex);
                return Json(new { success = false, message = ex.InnerException?.Message ?? ex.Message });
            }
        }

        /// <summary>
        /// Searches product questions
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] string searchTerm, [FromQuery] int productId = 0)
        {
            try
            {
                var pagedQuestions = await _productQuestionService.GetAllQuestionsAsync(
                    searchText: searchTerm,
                    isApproved: true
                );

                var filteredList = pagedQuestions.Where(q => productId <= 0 || q.ProductId == productId);

                return Json(new
                {
                    success = true,
                    data = filteredList.Select(q => new
                    {
                        q.Id,
                        q.QuestionText,
                        Answer = q.AnswerText ?? "Cevaplanmadı",
                        CreatedOnUtc = q.CreatedOnUtc > new DateTime(1900, 1, 1)
                            ? q.CreatedOnUtc.ToString("dd.MM.yyyy HH:mm")
                            : "-"
                    })
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("Widgets.ProductQnA: arama yapılamadı.", ex);
                return Json(new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Checks if the text contains profanity words
        /// </summary>
        private bool ContainsProfanity(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            try
            {
                string filePath = _fileProvider.MapPath("~/Plugins/Widgets.ProductQnA/BadWords.json");

                if (!_fileProvider.FileExists(filePath))
                    return false;

                string jsonContent = _fileProvider.ReadAllText(filePath, Encoding.UTF8);
                var filterData = JsonSerializer.Deserialize<BadWordModel>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (filterData?.Words == null || !filterData.Words.Any())
                    return false;

                text = text.ToLowerInvariant();

                foreach (var word in filterData.Words)
                {
                    if (!string.IsNullOrWhiteSpace(word))
                    {
                        var cleanWord = word.Trim().ToLowerInvariant();
                        if (text.Contains(cleanWord))
                        {
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.ErrorAsync("Widgets.ProductQnA: Argo kelime kontrolü sırasında hata oluştu.", ex).Wait();
            }

            return false;
        }
        #endregion
    }

    /// <summary>
    /// Represents the bad word model for JSON deserialization
    /// </summary>
    internal class BadWordModel
    {
        /// <summary>
        /// Gets or sets the list of bad words
        /// </summary>
        public List<string> Words { get; set; }
    }
}