using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Data.Mapping;

public class FeedEpidMap : NopEntityBuilder<FeedEpid>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(FeedEpid.EPID)).AsString(15).Nullable()
            .WithColumn(nameof(FeedEpid.ProductId)).AsInt32().NotNullable();
    }
}