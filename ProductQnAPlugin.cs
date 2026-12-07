using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Configuration;
using Nop.Core.Domain.Messages;
using Nop.Plugin.Widgets.ProductQnA.Domain;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;
using Nop.Web.Framework.Menu;
using Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models;

namespace Nop.Plugin.Widgets.ProductQnA
{
    /// <summary>
    /// Represents the product Q&A plugin
    /// </summary>
    public class ProductQnAPlugin : BasePlugin, IWidgetPlugin, IAdminMenuPlugin
    {
        #region Fields
        private readonly ILocalizationService _localizationService;
        private readonly ILanguageService _languageService;
        private readonly IWorkContext _workContext;
        private readonly IMessageTemplateService _messageTemplateService;
        private readonly IWebHelper _webHelper;
        private readonly ISettingService _settingService;

        #endregion

        /// <summary>
        /// Initializes a new instance of the ProductQnAPlugin class
        /// </summary>
        
        #region Ctor
        public ProductQnAPlugin(ILocalizationService localizationService,
            ILanguageService languageService,
            IWorkContext workContext,
            IMessageTemplateService messageTemplateService,
            IWebHelper webHelper,
            ISettingService settingService)
        {
            _localizationService = localizationService;
            _languageService = languageService;
            _workContext = workContext;
            _messageTemplateService = messageTemplateService;
            _webHelper = webHelper;
            _settingService = settingService;
        }
        #endregion

        /// <summary>
        /// Gets a value indicating whether to hide this plugin on the widget list page in the admin area
        /// </summary>
        public bool HideInWidgetList => false;

        /// <summary>
        /// Gets widget zones where this widget should be rendered
        /// </summary>
        #region Methods
        public Task<IList<string>> GetWidgetZonesAsync()
        {
            var zones = new List<string>
            {
                PublicWidgetZones.ProductDetailsOverviewTop,
                PublicWidgetZones.ProductDetailsAfterPictures,
                PublicWidgetZones.ProductDetailsBottom,
                
            };

            return Task.FromResult<IList<string>>(zones);
        }

        /// <summary>
        /// Gets a name of a view component for displaying widget
        /// </summary>
        public string GetWidgetViewComponentName(string widgetZone)
        {
            return "ProductQnA";
        }

        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return _webHelper.GetStoreLocation() + "Admin/ProductQuestionAdmin/Configure";
        }

        /// <summary>
        /// Manage site map nodes for the plugin
        /// </summary>
        public async Task ManageSiteMapAsync(SiteMapNode rootNode)
        {
            var vendor = await _workContext.GetCurrentVendorAsync();

            var questionsNode = new SiteMapNode
            {
                SystemName = "ProductQnA.Admin",
                Title = vendor != null
                    ? await _localizationService.GetResourceAsync("Widgets.ProductQnA.Vendor.Menu.Questions")
                    : await _localizationService.GetResourceAsync("Widgets.ProductQnA.Admin.Menu.Questions"),
                ControllerName = vendor != null ? "VendorProductQuestion" : "ProductQuestionAdmin",
                ActionName = "List",
                IconClass = "far fa-dot-circle",
                Visible = true
            };
            questionsNode.RouteValues.Add("area", "Admin");

            var catalogNode = rootNode.ChildNodes.FirstOrDefault(n => n.SystemName != null && n.SystemName.Equals("Catalog", System.StringComparison.InvariantCultureIgnoreCase));

            if (catalogNode != null)
            {
                var productReviewsNode = catalogNode.ChildNodes.FirstOrDefault(x => x.SystemName == "Product reviews");

                if (productReviewsNode != null)
                {
                    var index = catalogNode.ChildNodes.IndexOf(productReviewsNode);
                    catalogNode.ChildNodes.Insert(index + 1, questionsNode);
                }
                else
                {
                    catalogNode.ChildNodes.Add(questionsNode);
                }
            }
            else
            {
                rootNode.ChildNodes.Add(questionsNode);
            }
        }

        /// <summary>
        /// Get Turkish localization resources for the plugin
        /// </summary>
        private static Dictionary<string, string> GetTurkishResources()
        {
            return new Dictionary<string, string>
            {
                ["Widgets.ProductQnA.Admin.Menu.Questions"] = "Ürün soruları",
                ["Widgets.ProductQnA.Admin.List.PageTitle"] = "Ürün soruları",
                ["Widgets.ProductQnA.Admin.List.CreatedOnFrom"] = "Oluşturma tarihi",
                ["Widgets.ProductQnA.Admin.List.CreatedOnTo"] = "Bitiş tarihi",
                ["Widgets.ProductQnA.Admin.List.SearchText"] = "Soru / cevap metni",
                ["Widgets.ProductQnA.Admin.List.SearchApproved"] = "Onaylandı",
                ["Widgets.ProductQnA.Admin.List.SearchAnswered"] = "Cevaplandı",
                ["Widgets.ProductQnA.Admin.List.Options.All"] = "Tümü",
                ["Widgets.ProductQnA.Admin.List.Options.ApprovedOnly"] = "Sadece onaylı",
                ["Widgets.ProductQnA.Admin.List.Options.UnapprovedOnly"] = "Sadece onaysız",
                ["Widgets.ProductQnA.Admin.List.Options.AnsweredOnly"] = "Cevaplanmış",
                ["Widgets.ProductQnA.Admin.List.Options.UnansweredOnly"] = "Cevaplanmamış",
                ["Widgets.ProductQnA.Admin.Fields.Product"] = "Ürün",
                ["Widgets.ProductQnA.Admin.Fields.Customer"] = "Müşteri",
                ["Widgets.ProductQnA.Admin.Fields.Question"] = "Soru",
                ["Widgets.ProductQnA.Admin.Fields.Answer"] = "Cevap",
                ["Widgets.ProductQnA.Admin.Fields.IsApproved"] = "Onaylı",
                ["Widgets.ProductQnA.Admin.Fields.CreatedOn"] = "Tarih",
                ["Widgets.ProductQnA.Admin.Fields.Actions"] = "İşlemler",
                ["Widgets.ProductQnA.Admin.Search"] = "Ara",
                ["Widgets.ProductQnA.Admin.NotAnswered"] = "Cevaplanmadı",
                ["Widgets.ProductQnA.Admin.Approve"] = "Onayla",
                ["Widgets.ProductQnA.Admin.Reject"] = "Reddet",
                ["Widgets.ProductQnA.Admin.Reject.Confirm"] = "Bu soru reddedilip silinecek. Onaylıyor musunuz?",
                ["Widgets.ProductQnA.Admin.WaitingVendor"] = "Satıcı cevabı bekleniyor",
                ["Widgets.ProductQnA.Admin.Answer"] = "Cevapla",
                ["Widgets.ProductQnA.Admin.Delete"] = "Sil",
                ["Widgets.ProductQnA.Admin.Delete.Confirm"] = "Bu soru silinsin mi?",
                ["Widgets.ProductQnA.Admin.Failed"] = "İşlem başarısız",
                ["Widgets.ProductQnA.Vendor.Menu.Questions"] = "Ürün soruları",
                ["Widgets.ProductQnA.Vendor.List.PageTitle"] = "Ürünlerime gelen sorular",
                ["Widgets.ProductQnA.Public.Title"] = "Ürün Soru & Cevapları",
                ["Widgets.ProductQnA.Public.QuestionCount"] = "({0} soru soruldu)",
                ["Widgets.ProductQnA.Public.Answer"] = "Cevap:",
                ["Widgets.ProductQnA.Public.AskButton"] = "Soru Sor",
                ["Widgets.ProductQnA.Public.CancelButton"] = "Vazgeç",
                ["Widgets.ProductQnA.Public.SubmitButton"] = "Gönder",
                ["Widgets.ProductQnA.Public.Placeholder"] = "Sorunuzu yazın...",
                ["Widgets.ProductQnA.Public.EmptyQuestion"] = "Lütfen sorunuzu yazın.",
                ["Widgets.ProductQnA.Public.Success"] = "Sorunuz başarıyla gönderildi, onay bekliyor.",
                ["Widgets.ProductQnA.Public.Error"] = "Bir hata oluştu",
                ["Widgets.ProductQnA.Public.ConnectionError"] = "Sunucuya bağlanırken bir hata oluştu.",
                ["Widgets.ProductQnA.Public.InvalidRequest"] = "Geçersiz istek.",
                ["Widgets.ProductQnA.Public.NoAnswerYet"] = "Henüz cevaplanmadı",
                ["Widgets.ProductQnA.Public.ShowMore"] = "Daha fazla soru göster",
                ["Widgets.ProductQnA.Public.ShowLess"] = "Daha az göster",
                ["Widgets.ProductQnA.Fields.DisplayOnOverviewTop"] = "Ürün Detay Üst Kısımda Göster",
                ["Widgets.ProductQnA.Fields.DisplayOnAfterPictures"] = "Resimlerden Sonra Göster",
                ["Widgets.ProductQnA.Fields.DisplayOnBottom"] = "Ürün Detay Alt Kısımda Göster"
            };
        }

        /// <summary>
        /// Get English localization resources for the plugin
        /// </summary>
        private static Dictionary<string, string> GetEnglishResources()
        {
            return new Dictionary<string, string>
            {
                ["Widgets.ProductQnA.Admin.Menu.Questions"] = "Product questions",
                ["Widgets.ProductQnA.Admin.List.PageTitle"] = "Product questions",
                ["Widgets.ProductQnA.Admin.List.CreatedOnFrom"] = "Created on from",
                ["Widgets.ProductQnA.Admin.List.CreatedOnTo"] = "Created on to",
                ["Widgets.ProductQnA.Admin.List.SearchText"] = "Question / answer text",
                ["Widgets.ProductQnA.Admin.List.SearchApproved"] = "Approved",
                ["Widgets.ProductQnA.Admin.List.SearchAnswered"] = "Answered",
                ["Widgets.ProductQnA.Admin.List.Options.All"] = "All",
                ["Widgets.ProductQnA.Admin.List.Options.ApprovedOnly"] = "Approved only",
                ["Widgets.ProductQnA.Admin.List.Options.UnapprovedOnly"] = "Unapproved only",
                ["Widgets.ProductQnA.Admin.List.Options.AnsweredOnly"] = "Answered only",
                ["Widgets.ProductQnA.Admin.List.Options.UnansweredOnly"] = "Unanswered only",
                ["Widgets.ProductQnA.Admin.Fields.Product"] = "Product",
                ["Widgets.ProductQnA.Admin.Fields.Customer"] = "Customer",
                ["Widgets.ProductQnA.Admin.Fields.Question"] = "Question",
                ["Widgets.ProductQnA.Admin.Fields.Answer"] = "Answer",
                ["Widgets.ProductQnA.Admin.Fields.IsApproved"] = "Approved",
                ["Widgets.ProductQnA.Admin.Fields.CreatedOn"] = "Created on",
                ["Widgets.ProductQnA.Admin.Fields.Actions"] = "Actions",
                ["Widgets.ProductQnA.Admin.Search"] = "Search",
                ["Widgets.ProductQnA.Admin.NotAnswered"] = "Not answered",
                ["Widgets.ProductQnA.Admin.Approve"] = "Approve",
                ["Widgets.ProductQnA.Admin.Reject"] = "Reject",
                ["Widgets.ProductQnA.Admin.Reject.Confirm"] = "This question will be rejected and deleted. Continue?",
                ["Widgets.ProductQnA.Admin.WaitingVendor"] = "Waiting for vendor answer",
                ["Widgets.ProductQnA.Admin.Answer"] = "Answer",
                ["Widgets.ProductQnA.Admin.Delete"] = "Delete",
                ["Widgets.ProductQnA.Admin.Delete.Confirm"] = "Are you sure you want to delete this question?",
                ["Widgets.ProductQnA.Admin.Failed"] = "Operation failed",
                ["Widgets.ProductQnA.Vendor.Menu.Questions"] = "Product questions",
                ["Widgets.ProductQnA.Vendor.List.PageTitle"] = "Questions on my products",
                ["Widgets.ProductQnA.Public.Title"] = "Product Q&A",
                ["Widgets.ProductQnA.Public.QuestionCount"] = "({0} questions asked)",
                ["Widgets.ProductQnA.Public.Answer"] = "Answer:",
                ["Widgets.ProductQnA.Public.AskButton"] = "Ask a question",
                ["Widgets.ProductQnA.Public.CancelButton"] = "Cancel",
                ["Widgets.ProductQnA.Public.SubmitButton"] = "Submit",
                ["Widgets.ProductQnA.Public.Placeholder"] = "Write your question...",
                ["Widgets.ProductQnA.Public.EmptyQuestion"] = "Please write your question.",
                ["Widgets.ProductQnA.Public.Success"] = "Your question has been submitted and is awaiting approval.",
                ["Widgets.ProductQnA.Public.Error"] = "An error occurred",
                ["Widgets.ProductQnA.Public.ConnectionError"] = "An error occurred while connecting to the server.",
                ["Widgets.ProductQnA.Public.InvalidRequest"] = "Invalid request.",
                ["Widgets.ProductQnA.Public.NoAnswerYet"] = "Not answered yet",
                ["Widgets.ProductQnA.Public.ShowMore"] = "Show more questions",
                ["Widgets.ProductQnA.Public.ShowLess"] = "Show less",
                ["Widgets.ProductQnA.Fields.DisplayOnOverviewTop"] = "Display on product details overview top",
                ["Widgets.ProductQnA.Fields.DisplayOnAfterPictures"] = "Display after pictures",
                ["Widgets.ProductQnA.Fields.DisplayOnBottom"] = "Display on product details bottom"
            };
        }

        /// <summary>
        /// Install plugin and register localization resources and message templates
        /// </summary>
        public override async Task InstallAsync()
        {
            var turkishResources = GetTurkishResources();
            var englishResources = GetEnglishResources();

            var languages = await _languageService.GetAllLanguagesAsync(showHidden: true);

            foreach (var language in languages)
            {
                var isTurkish = language.LanguageCulture?
                    .StartsWith("tr", System.StringComparison.InvariantCultureIgnoreCase) ?? false;

                await _localizationService.AddOrUpdateLocaleResourceAsync(
                    isTurkish ? turkishResources : englishResources,
                    language.Id);
            }

            var existingTemplates = await _messageTemplateService.GetAllMessageTemplatesAsync(storeId: 0);
            if (!existingTemplates.Any(t => t.Name == "ProductQuestion.Notification"))
            {
                var messageTemplate = new MessageTemplate
                {
                    Name = "ProductQuestion.Notification",
                    BccEmailAddresses = string.Empty,
                    Subject = "%Store.Name%: Yeni bir soru eklendi",
                    Body = "<p>Merhaba,</p><p>%Product.Name% ürününüz için yeni bir soru soruldu:</p><p>%Question.Text%</p>",
                    IsActive = true,
                    AttachedDownloadId = 0,
                    LimitedToStores = false
                };

                await _messageTemplateService.InsertMessageTemplateAsync(messageTemplate);
            }

            if (!existingTemplates.Any(t => t.Name == "ProductQuestion.AnswerNotification"))
            {
                var customerTemplate = new MessageTemplate
                {
                    Name = "ProductQuestion.AnswerNotification",
                    BccEmailAddresses = string.Empty,
                    Subject = "%Store.Name%: Sorunuz yanıtlandı",
                    Body = "<p>Merhaba,</p><p><strong>%Product.Name%</strong> ürününüz için sorduğunuz soru yanıtlandı:</p><p><strong>Sorunuz:</strong> %Question.Text%</p><p><strong>Cevap:</strong> %Answer.Text%</p>",
                    IsActive = true,
                    AttachedDownloadId = 0,
                    LimitedToStores = false
                };

                await _messageTemplateService.InsertMessageTemplateAsync(customerTemplate);
            }

            if (!existingTemplates.Any(t => t.Name == "ProductQuestion.Rejected"))
            {
                var rejectedTemplate = new MessageTemplate
                {
                    Name = "ProductQuestion.Rejected",
                    BccEmailAddresses = string.Empty,
                    Subject = "%Store.Name%: Ürün sorunuz reddedildi",
                    Body = "<p>Merhaba,</p><p><strong>%Product.Name%</strong> ürününüz için sormuş olduğunuz soru onaylanmamıştır.</p><p><strong>Sorunuz:</strong> %Question.Text%</p>",
                    IsActive = true,
                    AttachedDownloadId = 0,
                    LimitedToStores = false
                };

                await _messageTemplateService.InsertMessageTemplateAsync(rejectedTemplate);
            }

            await base.InstallAsync();
        }

        /// <summary>
        /// Uninstall plugin and remove localization resources and message templates
        /// </summary>
        public override async Task UninstallAsync()
        {
            await _localizationService.DeleteLocaleResourcesAsync("Widgets.ProductQnA");

            var templates = await _messageTemplateService.GetAllMessageTemplatesAsync(storeId: 0);
            var template = templates.FirstOrDefault(t => t.Name == "ProductQuestion.Notification");
            if (template != null)
            {
                await _messageTemplateService.DeleteMessageTemplateAsync(template);
            }

            var customerTemplate = templates.FirstOrDefault(t => t.Name == "ProductQuestion.AnswerNotification");
            if (customerTemplate != null)
            {
                await _messageTemplateService.DeleteMessageTemplateAsync(customerTemplate);
            }

            var rejectedTemplate = templates.FirstOrDefault(t => t.Name == "ProductQuestion.Rejected");
            if (rejectedTemplate != null)
            {
                await _messageTemplateService.DeleteMessageTemplateAsync(rejectedTemplate);
            }

            await base.UninstallAsync();
        }
    }
    #endregion

}