using System.Xml.Linq;
using Microsoft.AspNetCore.Hosting;
using Nop.Plugin.Misc.DataFeed.Models.Feed;

namespace Nop.Plugin.Misc.DataFeed.Services;

public class FeedSchemaService : IFeedSchemaService
{
    #region Fields

    private readonly IWebHostEnvironment _webHostEnvironment;

    #endregion

    #region Constructor

    public FeedSchemaService(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    #endregion

    #region Utilities

    private string GetSchemaDirectory()
    {
        var pluginPath = Path.Combine(
            _webHostEnvironment.ContentRootPath,
            "Plugins",
            "Misc.DataFeed",
            "FeedSchema",
            "Schemas");

        return pluginPath;
    }

    private FeedSchemaModel? ParseSchemaFile(string filePath)
    {
        try
        {
            var doc = XDocument.Load(filePath);
            var root = doc.Root;

            if (root == null)
                return null;

            var schema = new FeedSchemaModel
            {
                Name = root.Attribute("Name")?.Value ?? Path.GetFileNameWithoutExtension(filePath),
                DisplayName = root.Attribute("DisplayName")?.Value ?? string.Empty,
                Group = root.Attribute("Group")?.Value ?? "Other",
                ImageFileName = root.Attribute("ImageFileName")?.Value ?? string.Empty,
                FileFormat = root.Attribute("FileFormat")?.Value ?? "XML"
            };

            var attributes = root.Element("FeedAttributes")?.Elements("FeedAttribute");
            if (attributes != null)
            {
                foreach (var attr in attributes)
                {
                    schema.Attributes.Add(new FeedAttributeModel
                    {
                        Id = int.TryParse(attr.Element("Id")?.Value, out var id) ? id : 0,
                        Caption = attr.Element("FeedCaption")?.Value ?? string.Empty,
                        FeedName = attr.Element("FeedName")?.Value ?? string.Empty,
                        FieldNameCode = attr.Element("FieldNameCode")?.Value ?? string.Empty,
                        CharsLimit = int.TryParse(attr.Element("CharsLimit")?.Value, out var chars) ? chars : 0,
                        DefaultValue = attr.Element("DefaultValue")?.Value,
                        PostProcessAction = attr.Element("PostProcessAction")?.Value ?? "None",
                        UseCData = bool.TryParse(attr.Element("UseCData")?.Value, out var cdata) && cdata,
                        IsAdvanced = bool.TryParse(attr.Element("IsAdvanced")?.Value, out var adv) && adv,
                        IsRequired = bool.TryParse(attr.Element("IsRequired")?.Value, out var req) && req,
                        IgnoreNullOrEmpty = bool.TryParse(attr.Element("IgnoreNullOrEmpty")?.Value, out var ignore) && ignore
                    });
                }
            }

            return schema;
        }
        catch
        {
            return null;
        }
    }

    #endregion

    #region Methods

    public string GetSchemaFolderPath() => GetSchemaDirectory();

    public async Task<IList<FeedSchemaModel>> GetAllSchemasAsync()
    {
        var result = new List<FeedSchemaModel>();
        var directory = GetSchemaDirectory();

        if (!Directory.Exists(directory))
            return result;

        var files = Directory.GetFiles(directory, "*.xml", SearchOption.TopDirectoryOnly);

        await Task.Run(() =>
        {
            foreach (var file in files.OrderBy(f => f))
            {
                var schema = ParseSchemaFile(file);
                if (schema != null)
                    result.Add(schema);
            }
        });

        return result;
    }

    public async Task<FeedSchemaModel?> GetSchemaByNameAsync(string name)
    {
        if (string.IsNullOrEmpty(name))
            return null;

        var schemas = await GetAllSchemasAsync();
        return schemas.FirstOrDefault(s =>
            s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IList<string>> GetSchemaGroupsAsync()
    {
        var schemas = await GetAllSchemasAsync();
        return schemas
            .Select(s => s.Group)
            .Distinct()
            .OrderBy(g => g)
            .ToList();
    }

    #endregion
}