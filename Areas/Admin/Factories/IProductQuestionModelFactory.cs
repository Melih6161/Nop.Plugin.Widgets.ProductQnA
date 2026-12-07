using System.Threading.Tasks;
using Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Models;

namespace Nop.Plugin.Widgets.ProductQnA.Areas.Admin.Factories
{
    /// <summary>
    /// Represents the product question model factory interface
    /// </summary>
    public interface IProductQuestionModelFactory
    {
        /// <summary>
        /// Prepare search model for product question
        /// </summary>
        Task<ProductQuestionSearchModel> PrepareSearchModelAsync(ProductQuestionSearchModel searchModel);

        /// <summary>
        /// Prepare list model for product question
        /// </summary>
        Task<ProductQuestionListModel> PrepareListModelAsync(ProductQuestionSearchModel searchModel);
    }
}