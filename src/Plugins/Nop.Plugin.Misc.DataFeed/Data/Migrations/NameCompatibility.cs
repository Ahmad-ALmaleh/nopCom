using Nop.Data.Mapping;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Data.Migrations;

public class NameCompatibility : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new()
    {
        { typeof(FeedRecord),      "KAA_FeedRec" },
        { typeof(FeedCategory),    "KAA_FeedCategory" },
        { typeof(FeedProduct),     "KAA_FeedProduct" },
        { typeof(FeedRequirement), "KAA_FeedRequirement" },
        { typeof(FeedAsin),        "KAA_FeedASIN" },
        { typeof(FeedEpid),        "KAA_FeedEPID" }
    };

    public Dictionary<(Type, string), string> ColumnName => new();
}