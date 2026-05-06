using Nop.Core;

namespace Nop.Plugin.Misc.DataFeed.Domain;

public class FeedRecord : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? CategoryPathDelimiter { get; set; }
    public string? DefaultMapCategory { get; set; }
    public string? ExportFileName { get; set; }
    public string? MerchantId { get; set; }
    public string? Header1 { get; set; }
    public string? LastFeedFile { get; set; }
    public string? LastCompressedFeedFile { get; set; }
    public int TypeFeedId { get; set; }
    public int StoreId { get; set; }
    public int LanguageId { get; set; }
    public int CurrencyId { get; set; }
    public string? AdminComment { get; set; }
    public int EncodingId { get; set; }
    public bool EnableScheduler { get; set; }
    public int ProductPictureSize { get; set; }
    public string? FTPSettingsXML { get; set; }
    public string? SheduleSettingsXML { get; set; }
    public bool Compression { get; set; }
    public int DecimalDelimiterId { get; set; }
    public int PriceFormatId { get; set; }
    public int DatetimeFormatId { get; set; }
    public int PriceMarkup { get; set; }
    public bool UseStaticFileName { get; set; }
    public bool ExportGrouped { get; set; }
    public bool ExportProductCombinations { get; set; }
    public bool SkipMainProduct { get; set; }
}