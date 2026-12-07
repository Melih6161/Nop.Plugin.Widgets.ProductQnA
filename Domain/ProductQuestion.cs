using System;
using Nop.Core;

namespace Nop.Plugin.Widgets.ProductQnA.Domain
{
    /// <summary>
    /// Represents a product question
    /// </summary>
    public class ProductQuestion : BaseEntity
    {
        /// <summary>
        /// Gets or sets the product identifier
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the store identifier
        /// </summary>
        public int StoreId { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the question text
        /// </summary>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the answer text
        /// </summary>
        public string AnswerText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the question is approved
        /// </summary>
        public bool IsApproved { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the question is answered
        /// </summary>
        public bool IsAnswered { get; set; }

        /// <summary>
        /// Gets or sets the date and time of entity creation
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the date and time of when the question was answered
        /// </summary>
        public DateTime? AnsweredOnUtc { get; set; }
    }
}