using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models
{
    /// <summary>
    /// Represents a configuration model for the product Q&A plugin
    /// </summary>
    public record ConfigurationModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether to display product Q&A on overview top
        /// </summary>
        [NopResourceDisplayName("Plugins.Widgets.ProductQnA.Fields.DisplayOnOverviewTop")]
        public bool DisplayOnOverviewTop { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to display product Q&A after pictures
        /// </summary>
        [NopResourceDisplayName("Plugins.Widgets.ProductQnA.Fields.DisplayOnAfterPictures")]
        public bool DisplayOnAfterPictures { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to display product Q&A on bottom
        /// </summary>
        [NopResourceDisplayName("Plugins.Widgets.ProductQnA.Fields.DisplayOnBottom")]
        public bool DisplayOnBottom { get; set; }
    }
}