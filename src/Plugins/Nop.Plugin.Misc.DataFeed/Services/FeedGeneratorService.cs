using System.IO.Compression;
using System.Text;
using System.Xml;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Nop.Core.Domain.Catalog;
using Nop.Services.Catalog;
using Nop.Services.Media;
using Nop.Services.Seo;
using Nop.Services.Stores;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Services;

public class FeedGeneratorService : IFeedGeneratorService
{
    #region Fields

    private readonly IFeedService _feedService;
    private readonly IFeedSchemaService _feedSchemaService;
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IPictureService _pictureService;
    private readonly IUrlRecordService _urlRecordService;
    private readonly IStoreService _storeService;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ILogger<FeedGeneratorService> _logger;

    #endregion

    #region Constructor

    public FeedGeneratorService(
        IFeedService feedService,
        IFeedSchemaService feedSchemaService,
        IProductService productService,
        ICategoryService categoryService,
        IPictureService pictureService,
        IUrlRecordService urlRecordService,
        IStoreService storeService,
        IWebHostEnvironment webHostEnvironment,
        ILogger<FeedGeneratorService> logger)
    {
        _feedService = feedService;
        _feedSchemaService = feedSchemaService;
        _productService = productService;
        _categoryService = categoryService;
        _pictureService = pictureService;
        _urlRecordService = urlRecordService;
        _storeService = storeService;
        _webHostEnvironment = webHostEnvironment;
        _logger = logger;
    }

    #endregion

    #region Methods

    public async Task<GenerationResult> GenerateFeedAsync(int feedId)
    {
        var result = new GenerationResult();

        try
        {
            // 1. جلب بيانات الفيد
            var feed = await _feedService.GetFeedByIdAsync(feedId);
            if (feed == null)
            {
                result.Errors.Add($"Feed with ID {feedId} not found.");
                return result;
            }

            // 2. جلب القالب
            var schema = await _feedSchemaService.GetSchemaByNameAsync(feed.TypeFeedId.ToString());
            if (schema == null)
            {
                result.Errors.Add($"Schema not found for feed type {feed.TypeFeedId}.");
                return result;
            }

            // 3. جلب المنتجات
            var products = await GetProductsForFeedAsync(feed);

            // 4. تحديد مسار الملف
            var outputFolder = GetOutputFolder();
            Directory.CreateDirectory(outputFolder);

            var fileName = BuildFileName(feed);
            var filePath = Path.Combine(outputFolder, fileName);

            // 5. توليد الملف حسب النوع
            await GenerateXmlFileAsync(feed, schema, products, filePath, result);

            // 6. ضغط الملف إن طُلب
            if (feed.Compression && result.Success)
            {
                var compressedPath = filePath + ".gz";
                await CompressFileAsync(filePath, compressedPath);
                result.CompressedFilePath = compressedPath;
                feed.LastCompressedFeedFile = Path.GetFileName(compressedPath);
            }

            // 7. تحديث بيانات الفيد
            if (result.Success)
            {
                feed.LastFeedFile = Path.GetFileName(filePath);
                result.FilePath = filePath;
                await _feedService.UpdateFeedAsync(feed);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating feed {FeedId}", feedId);
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    #endregion

    #region Utilities

    private string GetOutputFolder()
    {
        return Path.Combine(
            _webHostEnvironment.ContentRootPath,
            "Plugins",
            "Misc.DataFeed",
            "GeneratedFeeds");
    }

    private string BuildFileName(FeedRecord feed)
    {
        if (feed.UseStaticFileName)
            return $"{feed.ExportFileName ?? "feed"}.xml";

        var now = DateTime.UtcNow;
        var name = (feed.ExportFileName ?? "feed")
            .Replace("%yyyy%", now.Year.ToString())
            .Replace("%mm%", now.Month.ToString("00"))
            .Replace("%dd%", now.Day.ToString("00"))
            .Replace("%hh%", now.Hour.ToString("00"))
            .Replace("%mi%", now.Minute.ToString("00"));

        return $"{name}.xml";
    }

    private async Task<IList<Product>> GetProductsForFeedAsync(FeedRecord feed)
    {
        // جلب الفئات المُفعَّلة في الفيد
        var feedCategories = await _feedService.GetFeedCategoriesByFeedIdAsync(feed.Id);
        var activeCategoryIds = feedCategories
            .Where(fc => fc.TypeActiveId == (int)TypeActiveId.Yes ||
                         fc.TypeActiveId == (int)TypeActiveId.Inherited)
            .Select(fc => fc.CategoryId)
            .ToList();

        if (!activeCategoryIds.Any())
        {
            // إذا لم تُحدَّد فئات نصدر كل المنتجات
            var allProducts = await _productService.SearchProductsAsync(
                storeId: feed.StoreId,
                pageSize: int.MaxValue);
            return allProducts.ToList();
        }

        var products = new List<Product>();
        foreach (var categoryId in activeCategoryIds)
        {
            var categoryProducts = await _productService.SearchProductsAsync(
                categoryIds: new List<int> { categoryId },
                storeId: feed.StoreId,
                pageSize: int.MaxValue);
            products.AddRange(categoryProducts);
        }

        // إزالة المكرر
        return products.DistinctBy(p => p.Id).ToList();
    }

    private async Task GenerateXmlFileAsync(
        FeedRecord feed,
        Models.Feed.FeedSchemaModel schema,
        IList<Product> products,
        string filePath,
        GenerationResult result)
    {
        var encoding = GetEncoding(feed.EncodingId);

        var settings = new XmlWriterSettings
        {
            Encoding = encoding,
            Indent = true,
            Async = true
        };

        await using var writer = XmlWriter.Create(filePath, settings);

        await writer.WriteStartDocumentAsync();
        await writer.WriteStartElementAsync(null, "rss", null);
        await writer.WriteAttributeStringAsync(null, "version", null, "2.0");
        await writer.WriteStartElementAsync(null, "channel", null);

        foreach (var product in products)
        {
            try
            {
                await WriteProductElementAsync(writer, product, feed, schema);
                result.ProductsExported++;
            }
            catch (Exception ex)
            {
                result.SkippedProducts.Add(new SkippedProduct
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Reason = ex.Message
                });
                result.ProductsSkipped++;
            }
        }

        await writer.WriteEndElementAsync(); // channel
        await writer.WriteEndElementAsync(); // rss
        await writer.WriteEndDocumentAsync();

        result.Success = true;
    }

    private async Task WriteProductElementAsync(
        XmlWriter writer,
        Product product,
        FeedRecord feed,
        Models.Feed.FeedSchemaModel schema)
    {
        await writer.WriteStartElementAsync(null, "item", null);

        foreach (var attribute in schema.Attributes.Where(a => !a.IsAdvanced || true))
        {
            var value = await GetFieldValueAsync(product, attribute.FieldNameCode, feed);

            if (string.IsNullOrEmpty(value))
            {
                if (!string.IsNullOrEmpty(attribute.DefaultValue))
                    value = attribute.DefaultValue;
                else if (attribute.IgnoreNullOrEmpty)
                    continue;
            }

            if (attribute.CharsLimit > 0 && value?.Length > attribute.CharsLimit)
                value = value[..attribute.CharsLimit];

            await writer.WriteStartElementAsync("g", attribute.FeedName, "http://base.google.com/ns/1.0");

            if (attribute.UseCData)
                await writer.WriteCDataAsync(value ?? string.Empty);
            else
                await writer.WriteStringAsync(value ?? string.Empty);

            await writer.WriteEndElementAsync();
        }

        await writer.WriteEndElementAsync(); // item
    }

    private async Task<string?> GetFieldValueAsync(Product product, string fieldNameCode, FeedRecord feed)
    {
        return fieldNameCode switch
        {
            "Name" => product.Name,
            "FullDescription" => product.FullDescription,
            "ShortDescription" => product.ShortDescription,
            "Price" => product.Price.ToString("F2"),
            "Sku" => product.Sku,
            "Gtin" => product.Gtin,
            "ManufacturerPartNumber" => product.ManufacturerPartNumber,
            "StockQuantity" => product.StockQuantity.ToString(),
            "Weight" => product.Weight.ToString("F2"),
            "Id" => product.Id.ToString(),
            "Url" => await GetProductUrlAsync(product),
            "Picture" => await GetProductPictureUrlAsync(product, feed.ProductPictureSize),
            _ => null
        };
    }

    private async Task<string?> GetProductUrlAsync(Product product)
    {
        var slug = await _urlRecordService.GetSeNameAsync(product);
        return $"/{slug}";
    }

    private async Task<string?> GetProductPictureUrlAsync(Product product, int targetSize)
    {
        var pictures = await _pictureService.GetPicturesByProductIdAsync(product.Id, 1);
        if (!pictures.Any())
            return null;

        return (await _pictureService.GetPictureUrlAsync(pictures.First(), targetSize)).Url;
    }

    private static Encoding GetEncoding(int encodingId)
    {
        return encodingId switch
        {
            1 => Encoding.UTF8,
            2 => Encoding.Unicode,
            3 => Encoding.ASCII,
            _ => Encoding.UTF8
        };
    }

    private static async Task CompressFileAsync(string sourceFilePath, string destinationFilePath)
    {
        await using var sourceStream = File.OpenRead(sourceFilePath);
        await using var destinationStream = File.Create(destinationFilePath);
        await using var gzipStream = new GZipStream(destinationStream, CompressionMode.Compress);
        await sourceStream.CopyToAsync(gzipStream);
    }

    #endregion
}