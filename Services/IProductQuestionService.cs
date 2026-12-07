using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Plugin.Widgets.ProductQnA.Domain;

namespace Nop.Plugin.Widgets.ProductQnA.Services
{
    /// <summary>
    /// Represents a product question service
    /// </summary>
    public interface IProductQuestionService
    {
        /// <summary>
        /// Inserts a product question
        /// </summary>
        Task InsertQuestionAsync(ProductQuestion question);

        /// <summary>
        /// Updates the product question
        /// </summary>
        Task UpdateQuestionAsync(ProductQuestion question);

        /// <summary>
        /// Deletes a product question
        /// </summary>
        Task DeleteQuestionAsync(ProductQuestion question);

        /// <summary>
        /// Gets a product question by identifier
        /// </summary>
        Task<ProductQuestion> GetByIdAsync(int id);

        /// <summary>
        /// Gets approved questions by product identifier
        /// </summary>
        Task<IList<ProductQuestion>> GetApprovedQuestionsByProductIdAsync(int productId, int storeId);

        /// <summary>
        /// Gets approved question count by product identifier
        /// </summary>
        Task<int> GetApprovedQuestionCountByProductIdAsync(int productId, int storeId);

        /// <summary>
        /// Gets all product questions
        /// </summary>
        Task<IPagedList<ProductQuestion>> GetAllQuestionsAsync(int pageIndex = 0, int pageSize = int.MaxValue,
            bool? isApproved = null, bool? isAnswered = null, string searchText = null,
            DateTime? createdOnFrom = null, DateTime? createdOnTo = null, int vendorId = 0);
    }
}