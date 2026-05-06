namespace Nop.Plugin.Misc.DataFeed.Models.Feed;

public class FeedSchemaModel
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Group { get; set; } = string.Empty;
    public string ImageFileName { get; set; } = string.Empty;
    public string FileFormat { get; set; } = "XML";
    public List<FeedAttributeModel> Attributes { get; set; } = new();
}

public class FeedAttributeModel
{
    public int Id { get; set; }
    public string Caption { get; set; } = string.Empty;
    public string FeedName { get; set; } = string.Empty;
    public string FieldNameCode { get; set; } = string.Empty;
    public int CharsLimit { get; set; }
    public string? DefaultValue { get; set; }
    public string PostProcessAction { get; set; } = "None";
    public bool UseCData { get; set; }
    public bool IsAdvanced { get; set; }
    public bool IsRequired { get; set; }
    public bool IgnoreNullOrEmpty { get; set; }
}