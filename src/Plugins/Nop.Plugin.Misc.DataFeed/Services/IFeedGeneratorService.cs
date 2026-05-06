namespace Nop.Plugin.Misc.DataFeed.Services;

public interface IFeedGeneratorService
{
    Task<GenerationResult> GenerateFeedAsync(int feedId);
}

public class GenerationResult
{
    public bool Success { get; set; }
    public string? FilePath { get; set; }
    public string? CompressedFilePath { get; set; }
    public int ProductsExported { get; set; }
    public int ProductsSkipped { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<SkippedProduct> SkippedProducts { get; set; } = new();
}

public class SkippedProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}