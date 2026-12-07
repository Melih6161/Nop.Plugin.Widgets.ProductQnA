using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.Widgets.ProductQnA.Domain;

namespace Nop.Plugin.Widgets.ProductQnA.Services
{
    /// <summary>
    /// Represents the product question service implementation
    /// </summary>
    public class ProductQuestionService : IProductQuestionService
    {
        #region Fields

        private readonly IRepository<ProductQuestion> _questionRepository;

        #endregion

        #region Ctor

        /// <summary>
        /// Ctor
        /// </summary>
        public ProductQuestionService(IRepository<ProductQuestion> questionRepository)
        {
            _questionRepository = questionRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Inserts a product question
        /// </summary>
        public async Task InsertQuestionAsync(ProductQuestion question)
        {
            ArgumentNullException.ThrowIfNull(question);
            await _questionRepository.InsertAsync(question);
        }

        /// <summary>
        /// Updates the product question
        /// </summary>
        public async Task UpdateQuestionAsync(ProductQuestion question)
        {
            ArgumentNullException.ThrowIfNull(question);
            await _questionRepository.UpdateAsync(question);
        }

        /// <summary>
        /// Deletes a product question
        /// </summary>
        public async Task DeleteQuestionAsync(ProductQuestion question)
        {
            ArgumentNullException.ThrowIfNull(question);
            await _questionRepository.DeleteAsync(question);
        }

        /// <summary>
        /// Gets a product question by identifier
        /// </summary>
        public async Task<ProductQuestion> GetByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _questionRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Gets approved questions by product identifier
        /// </summary>
        public async Task<IList<ProductQuestion>> GetApprovedQuestionsByProductIdAsync(int productId, int storeId)
        {
            if (productId <= 0)
                return new List<ProductQuestion>();

            var query = _questionRepository.Table
                .Where(q => q.ProductId == productId && q.IsApproved);

            if (storeId > 0)
                query = query.Where(q => q.StoreId == storeId || q.StoreId == 0);

            query = query.OrderByDescending(q => q.CreatedOnUtc);

            return await _questionRepository.GetAllAsync(_ => query);
        }

        /// <summary>
        /// Gets approved question count by product identifier
        /// </summary>
        public async Task<int> GetApprovedQuestionCountByProductIdAsync(int productId, int storeId)
        {
            if (productId <= 0)
                return 0;

            var query = _questionRepository.Table
                .Where(q => q.ProductId == productId && q.IsApproved);

            if (storeId > 0)
                query = query.Where(q => q.StoreId == storeId || q.StoreId == 0);

            return await query.CountAsync();
        }

        /// <summary>
        /// Gets all product questions
        /// </summary>
        public async Task<IPagedList<ProductQuestion>> GetAllQuestionsAsync(
            int pageIndex = 0, 
            int pageSize = int.MaxValue,
            bool? isApproved = null, 
            bool? isAnswered = null, 
            string searchText = null,
            DateTime? createdOnFrom = null, 
            DateTime? createdOnTo = null, 
            int vendorId = 0)
        {
            var query = _questionRepository.Table;

            if (isApproved.HasValue)
                query = query.Where(q => q.IsApproved == isApproved.Value);

            if (isAnswered.HasValue)
                query = query.Where(q => q.IsAnswered == isAnswered.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();
                query = query.Where(q => q.QuestionText.Contains(searchText) || (q.AnswerText != null && q.AnswerText.Contains(searchText)));
            }

            if (createdOnFrom.HasValue)
                query = query.Where(q => q.CreatedOnUtc >= createdOnFrom.Value);

            if (createdOnTo.HasValue)
                query = query.Where(q => q.CreatedOnUtc <= createdOnTo.Value);

            query = query.OrderByDescending(q => q.CreatedOnUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        #endregion
    }
}