using Nop.Core;

namespace Nop.Plugin.Misc.DataFeed.Domain;

public class FeedEpid : BaseEntity
{
    public string? EPID { get; set; }
    public int ProductId { get; set; }
}