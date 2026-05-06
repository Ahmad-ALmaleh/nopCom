using Nop.Plugin.Misc.DataFeed.Models.Feed;

namespace Nop.Plugin.Misc.DataFeed.Services;

public interface IFeedSchemaService
{
    Task<IList<FeedSchemaModel>> GetAllSchemasAsync();
    Task<FeedSchemaModel?> GetSchemaByNameAsync(string name);
    Task<IList<string>> GetSchemaGroupsAsync();
    string GetSchemaFolderPath();
}