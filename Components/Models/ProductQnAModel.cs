using System;
using System.Collections.Generic;

namespace Nop.Plugin.Widgets.ProductQnA.Components.Models
{
    /// <summary>
    /// Represents a product Q&A model
    /// </summary>
    public class ProductQnAModel
    {
        /// <summary>
        /// Gets or sets the product identifier
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Gets or sets the question count
        /// </summary>
        public int QuestionCount { get; set; }

        /// <summary>
        /// Gets or sets the sort order
        /// </summary>
        public string SortOrder { get; set; }

        /// <summary>
        /// Gets or sets the search term
        /// </summary>
        public string SearchTerm { get; set; }

        /// <summary>
        /// Gets or sets the list of product questions
        /// </summary>
        public List<ProductQnAItemModel> Questions { get; set; } = new();
    }

    /// <summary>
    /// Represents a product Q&A item model
    /// </summary>
    public class ProductQnAItemModel
    {
        /// <summary>
        /// Gets or sets the identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the question text
        /// </summary>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the answer text
        /// </summary>
        public string AnswerText { get; set; }

        /// <summary>
        /// Gets or sets the date and time of question creation
        /// </summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the date and time of when the question was answered
        /// </summary>
        public DateTime? AnsweredOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the name of who answered the question
        /// </summary>
        public string AnsweredBy { get; set; }
    }
}