using System;
using System.Collections.Generic;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models
{
    /// <summary>
    /// Represents a product question list page model
    /// </summary>
    public class ProductQuestionListPageModel
    {
        /// <summary>
        /// Gets or sets the search text
        /// </summary>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the approved status identifier for searching
        /// </summary>
        public int ApprovedId { get; set; }

        /// <summary>
        /// Gets or sets the answered status identifier for searching
        /// </summary>
        public int AnsweredId { get; set; }

        /// <summary>
        /// Gets or sets the page index
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// Gets or sets the total pages
        /// </summary>
        public int TotalPages { get; set; }

        /// <summary>
        /// Gets or sets the total count
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the list of product question rows
        /// </summary>
        public List<ProductQuestionRowModel> Questions { get; set; } = new();
    }

    /// <summary>
    /// Represents a product question row model
    /// </summary>
    public class ProductQuestionRowModel
    {
        /// <summary>
        /// Gets or sets the identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the product name
        /// </summary>
        public string ProductName { get; set; }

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
        /// Gets or sets the date and time of item creation in UTC
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }
    }
}
