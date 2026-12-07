using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models
{
    /// <summary>
    /// Represents a product question search model
    /// </summary>
    public partial record ProductQuestionSearchModel : BaseSearchModel
    {
        /// <summary>
        /// Initializes a new instance of the ProductQuestionSearchModel class
        /// </summary>
        public ProductQuestionSearchModel()
        {
            AvailableApprovedOptions = new List<SelectListItem>();
            AvailableAnsweredOptions = new List<SelectListItem>();
        }

        /// <summary>
        /// Gets or sets the creation date from
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.List.CreatedOnFrom")]
        [UIHint("DateNullable")]
        public DateTime? CreatedOnFrom { get; set; }

        /// <summary>
        /// Gets or sets the creation date to
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.List.CreatedOnTo")]
        [UIHint("DateNullable")]
        public DateTime? CreatedOnTo { get; set; }

        /// <summary>
        /// Gets or sets the search text
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.List.SearchText")]
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the search approved identifier
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.List.SearchApproved")]
        public int SearchApprovedId { get; set; }

        /// <summary>
        /// Gets or sets the search answered identifier
        /// </summary>
        [NopResourceDisplayName("Widgets.ProductQnA.Admin.List.SearchAnswered")]
        public int SearchAnsweredId { get; set; }

        /// <summary>
        /// Gets or sets the available approved options
        /// </summary>
        public IList<SelectListItem> AvailableApprovedOptions { get; set; }

        /// <summary>
        /// Gets or sets the available answered options
        /// </summary>
        public IList<SelectListItem> AvailableAnsweredOptions { get; set; }
    }
}