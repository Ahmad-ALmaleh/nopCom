using Nop.Core;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Services;

public interface IFeedService
{
    // FeedRecord CRUD
    Task<FeedRecord?> GetFeedByIdAsync(int id);
    Task<IPagedList<FeedRecord>> GetAllFeedsAsync(int typeFeedId = 0, int pageIndex = 0, int pageSize = int.MaxValue);
    Task InsertFeedAsync(FeedRecord feed);
    Task UpdateFeedAsync(FeedRecord feed);
    Task DeleteFeedAsync(FeedRecord feed);

    // FeedCategory
    Task<FeedCategory?> GetFeedCategoryByIdAsync(int id);
    Task<IList<FeedCategory>> GetFeedCategoriesByFeedIdAsync(int feedId);
    Task<FeedCategory?> GetFeedCategoryByFeedAndCategoryAsync(int feedId, int categoryId);
    Task InsertFeedCategoryAsync(FeedCategory feedCategory);
    Task UpdateFeedCategoryAsync(FeedCategory feedCategory);
    Task DeleteFeedCategoryAsync(FeedCategory feedCategory);

    // FeedProduct
    Task<FeedProduct?> GetFeedProductByIdAsync(int id);
    Task<IList<FeedProduct>> GetFeedProductsByFeedIdAsync(int feedId);
    Task<FeedProduct?> GetFeedProductByFeedAndProductAsync(int feedId, int productId);
    Task InsertFeedProductAsync(FeedProduct feedProduct);
    Task UpdateFeedProductAsync(FeedProduct feedProduct);
    Task DeleteFeedProductAsync(FeedProduct feedProduct);

    // FeedRequirement
    Task<FeedRequirement?> GetFeedRequirementByIdAsync(int id);
    Task<IList<FeedRequirement>> GetFeedRequirementsByFeedIdAsync(int feedId);
    Task InsertFeedRequirementAsync(FeedRequirement requirement);
    Task UpdateFeedRequirementAsync(FeedRequirement requirement);
    Task DeleteFeedRequirementAsync(FeedRequirement requirement);

    // FeedAsin
    Task<FeedAsin?> GetFeedAsinByProductIdAsync(int productId);
    Task InsertFeedAsinAsync(FeedAsin feedAsin);
    Task UpdateFeedAsinAsync(FeedAsin feedAsin);
    Task DeleteFeedAsinAsync(FeedAsin feedAsin);

    // FeedEpid
    Task<FeedEpid?> GetFeedEpidByProductIdAsync(int productId);
    Task InsertFeedEpidAsync(FeedEpid feedEpid);
    Task UpdateFeedEpidAsync(FeedEpid feedEpid);
    Task DeleteFeedEpidAsync(FeedEpid feedEpid);
}