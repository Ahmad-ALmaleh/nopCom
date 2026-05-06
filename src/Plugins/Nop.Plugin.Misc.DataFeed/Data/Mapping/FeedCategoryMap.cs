using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Data.Mapping;

public class FeedCategoryMap : NopEntityBuilder<FeedCategory>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(FeedCategory.CategoryMap)).AsString(1000).Nullable()
            .WithColumn(nameof(FeedCategory.FeedId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedCategory.CategoryId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedCategory.DefaultValuesXML)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(FeedCategory.TypeActiveId)).AsInt32().NotNullable();
    }
}