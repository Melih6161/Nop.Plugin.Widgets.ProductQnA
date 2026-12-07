using System.Collections.Generic;

namespace Nop.Plugin.Widgets.ProductQnA.Controllers.Models
{
    /// <summary>
    /// Represents an ask request model
    /// </summary>
    public class AskRequest
    {
        /// <summary>
        /// Gets or sets the product identifier
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the question text
        /// </summary>
        public string QuestionText { get; set; }
    }
}