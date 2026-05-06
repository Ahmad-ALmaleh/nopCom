using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Data.Mapping;

public class FeedProductMap : NopEntityBuilder<FeedProduct>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(FeedProduct.CategoryMap)).AsString(1000).Nullable()
            .WithColumn(nameof(FeedProduct.FeedId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedProduct.ProductId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedProduct.DefaultValuesXML)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(FeedProduct.TypeActiveId)).AsInt32().NotNullable();
    }
}