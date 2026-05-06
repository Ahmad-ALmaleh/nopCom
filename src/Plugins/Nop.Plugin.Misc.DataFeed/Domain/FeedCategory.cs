using Nop.Core;

namespace Nop.Plugin.Misc.DataFeed.Domain;

public class FeedCategory : BaseEntity
{
    public string? CategoryMap { get; set; }
    public int FeedId { get; set; }
    public int CategoryId { get; set; }
    public string? DefaultValuesXML { get; set; }
    public int TypeActiveId { get; set; }
}