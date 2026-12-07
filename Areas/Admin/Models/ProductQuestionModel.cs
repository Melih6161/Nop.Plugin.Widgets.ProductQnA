using System;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models
{
    /// <summary>
    /// Represents a product question model
    /// </summary>
    public partial record ProductQuestionModel : BaseNopEntityModel
    {
        /// <summary>
        /// Gets or sets the product identifier
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.Fields.Product")]
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the product name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.Fields.Customer")]
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the customer information
        /// </summary>
        public string CustomerInfo { get; set; }

        /// <summary>
        /// Gets or sets the question text
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.Fields.QuestionText")]
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the answer text
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.Fields.AnswerText")]
        public string AnswerText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the question is approved
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.Fields.IsApproved")]
        public bool IsApproved { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the question is answered
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.Fields.IsAnswered")]
        public bool IsAnswered { get; set; }

        /// <summary>
        /// Gets or sets the creation date
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.Fields.CreatedOn")]
        public DateTime CreatedOn { get; set; }
    }
}