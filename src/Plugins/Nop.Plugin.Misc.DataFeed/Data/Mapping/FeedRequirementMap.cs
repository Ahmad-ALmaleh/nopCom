using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Data.Mapping;

public class FeedRequirementMap : NopEntityBuilder<FeedRequirement>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(FeedRequirement.RequirementCategory)).AsString(30).Nullable()
            .WithColumn(nameof(FeedRequirement.RequirementProperty)).AsString(100).Nullable()
            .WithColumn(nameof(FeedRequirement.RequirementOperator)).AsString(20).Nullable()
            .WithColumn(nameof(FeedRequirement.RequirementValue)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(FeedRequirement.FeedId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRequirement.ParentId)).AsInt32().Nullable()
            .WithColumn(nameof(FeedRequirement.InteractionTypeId)).AsInt32().Nullable()
            .WithColumn(nameof(FeedRequirement.IsGroup)).AsBoolean().NotNullable();
    }
}