using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Data.Mapping;

public class FeedAsinMap : NopEntityBuilder<FeedAsin>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(FeedAsin.ASIN)).AsString(10).Nullable()
            .WithColumn(nameof(FeedAsin.ProductId)).AsInt32().NotNullable();
    }
}