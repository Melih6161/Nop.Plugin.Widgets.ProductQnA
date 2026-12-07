using Nop.Web.Framework.Models;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models
{
    /// <summary>
    /// Represents a product question list model
    /// </summary>
    public partial record ProductQuestionListModel : BasePagedListModel<ProductQuestionModel>
    {
    }
}