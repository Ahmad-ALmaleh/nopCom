using Nop.Core;

namespace Nop.Plugin.Misc.DataFeed.Domain;

public class FeedAsin : BaseEntity
{
    public string? ASIN { get; set; }
    public int ProductId { get; set; }
}