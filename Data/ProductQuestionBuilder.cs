using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Widgets.ProductQnA.Domain;

namespace Nop.Plugin.Widgets.ProductQnA.Data
{
    /// <summary>
    /// Represents a product question entity builder
    /// </summary>
    public class ProductQuestionBuilder : NopEntityBuilder<ProductQuestion>
    {
        /// <summary>
        /// Configure entity mapping
        /// </summary>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(ProductQuestion.QuestionText)).AsString(int.MaxValue).NotNullable()
                .WithColumn(nameof(ProductQuestion.AnswerText)).AsString(int.MaxValue).Nullable()
                .WithColumn(nameof(ProductQuestion.ProductId)).AsInt32().NotNullable()
                .WithColumn(nameof(ProductQuestion.CustomerId)).AsInt32().NotNullable()
                .WithColumn(nameof(ProductQuestion.StoreId)).AsInt32().NotNullable();
        }
    }
}