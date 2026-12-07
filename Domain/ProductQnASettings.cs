using Nop.Core.Configuration;

namespace Nop.Plugin.Widgets.ProductQnA.Domain
{
    /// <summary>
    /// Represents settings for the product Q&A plugin
    /// </summary>
    public class ProductQnASettings : ISettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether to display product Q&A on overview top
        /// </summary>
        public bool DisplayOnOverviewTop { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to display product Q&A after pictures
        /// </summary>
        public bool DisplayOnAfterPictures { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to display product Q&A on bottom
        /// </summary>
        public bool DisplayOnBottom { get; set; } = true;
        
    }
}