using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Data.Mapping;

public class FeedRecordMap : NopEntityBuilder<FeedRecord>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(FeedRecord.Name)).AsString(100).NotNullable()
            .WithColumn(nameof(FeedRecord.CategoryPathDelimiter)).AsString(1).Nullable()
            .WithColumn(nameof(FeedRecord.DefaultMapCategory)).AsString(1000).Nullable()
            .WithColumn(nameof(FeedRecord.ExportFileName)).AsString(100).Nullable()
            .WithColumn(nameof(FeedRecord.MerchantId)).AsString(100).Nullable()
            .WithColumn(nameof(FeedRecord.Header1)).AsString(500).Nullable()
            .WithColumn(nameof(FeedRecord.LastFeedFile)).AsString(100).Nullable()
            .WithColumn(nameof(FeedRecord.LastCompressedFeedFile)).AsString(100).Nullable()
            .WithColumn(nameof(FeedRecord.TypeFeedId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.StoreId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.LanguageId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.CurrencyId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.AdminComment)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(FeedRecord.EncodingId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.EnableScheduler)).AsBoolean().NotNullable()
            .WithColumn(nameof(FeedRecord.ProductPictureSize)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.FTPSettingsXML)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(FeedRecord.SheduleSettingsXML)).AsString(int.MaxValue).Nullable()
            .WithColumn(nameof(FeedRecord.Compression)).AsBoolean().NotNullable()
            .WithColumn(nameof(FeedRecord.DecimalDelimiterId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.PriceFormatId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.DatetimeFormatId)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.PriceMarkup)).AsInt32().NotNullable()
            .WithColumn(nameof(FeedRecord.UseStaticFileName)).AsBoolean().NotNullable()
            .WithColumn(nameof(FeedRecord.ExportGrouped)).AsBoolean().NotNullable()
            .WithColumn(nameof(FeedRecord.ExportProductCombinations)).AsBoolean().NotNullable()
            .WithColumn(nameof(FeedRecord.SkipMainProduct)).AsBoolean().NotNullable();
    }
}