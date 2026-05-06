using Microsoft.EntityFrameworkCore;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Data;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Services;

public class FeedService : IFeedService
{
    #region Cache Keys

    private static readonly string FEEDS_ALL_KEY = "Nop.datafeed.feeds.all-{0}-{1}-{2}";
    private static readonly string FEEDS_PATTERN_KEY = "Nop.datafeed.feeds.";

    #endregion

    #region Fields

    private readonly IRepository<FeedRecord> _feedRepository;
    private readonly IRepository<FeedCategory> _feedCategoryRepository;
    private readonly IRepository<FeedProduct> _feedProductRepository;
    private readonly IRepository<FeedRequirement> _feedRequirementRepository;
    private readonly IRepository<FeedAsin> _feedAsinRepository;
    private readonly IRepository<FeedEpid> _feedEpidRepository;
    private readonly IStaticCacheManager _cacheManager;

    #endregion

    #region Constructor

    public FeedService(
        IRepository<FeedRecord> feedRepository,
        IRepository<FeedCategory> feedCategoryRepository,
        IRepository<FeedProduct> feedProductRepository,
        IRepository<FeedRequirement> feedRequirementRepository,
        IRepository<FeedAsin> feedAsinRepository,
        IRepository<FeedEpid> feedEpidRepository,
        IStaticCacheManager cacheManager)
    {
        _feedRepository = feedRepository;
        _feedCategoryRepository = feedCategoryRepository;
        _feedProductRepository = feedProductRepository;
        _feedRequirementRepository = feedRequirementRepository;
        _feedAsinRepository = feedAsinRepository;
        _feedEpidRepository = feedEpidRepository;
        _cacheManager = cacheManager;
    }

    #endregion

    #region FeedRecord

    public async Task<FeedRecord?> GetFeedByIdAsync(int id)
    {
        if (id == 0)
            return null;

        return await _feedRepository.GetByIdAsync(id, cache =>
            cache.PrepareKeyForDefaultCache(new CacheKey(
                $"Nop.datafeed.feed.byid-{id}")));
    }

    public async Task<IPagedList<FeedRecord>> GetAllFeedsAsync(
        int typeFeedId = 0,
        int pageIndex = 0,
        int pageSize = int.MaxValue)
    {
        var query = _feedRepository.Table;

        if (typeFeedId > 0)
            query = query.Where(f => f.TypeFeedId == typeFeedId);

        query = query.OrderBy(f => f.Name);

        return await query.ToPagedListAsync(pageIndex, pageSize);
    }

    public async Task InsertFeedAsync(FeedRecord feed)
    {
        ArgumentNullException.ThrowIfNull(feed);

        await _feedRepository.InsertAsync(feed);
        await _cacheManager.RemoveByPrefixAsync(FEEDS_PATTERN_KEY);
    }

    public async Task UpdateFeedAsync(FeedRecord feed)
    {
        ArgumentNullException.ThrowIfNull(feed);

        await _feedRepository.UpdateAsync(feed);
        await _cacheManager.RemoveByPrefixAsync(FEEDS_PATTERN_KEY);
    }

    public async Task DeleteFeedAsync(FeedRecord feed)
    {
        ArgumentNullException.ThrowIfNull(feed);

        await _feedRepository.DeleteAsync(feed);
        await _cacheManager.RemoveByPrefixAsync(FEEDS_PATTERN_KEY);
    }

    #endregion

    #region FeedCategory

    public async Task<FeedCategory?> GetFeedCategoryByIdAsync(int id)
    {
        if (id == 0)
            return null;

        return await _feedCategoryRepository.GetByIdAsync(id);
    }

    public async Task<IList<FeedCategory>> GetFeedCategoriesByFeedIdAsync(int feedId)
    {
        var query = _feedCategoryRepository.Table
            .Where(fc => fc.FeedId == feedId)
            .AsNoTracking();

        return await query.ToListAsync();
    }

    public async Task<FeedCategory?> GetFeedCategoryByFeedAndCategoryAsync(int feedId, int categoryId)
    {
        return await _feedCategoryRepository.Table
            .AsNoTracking()
            .FirstOrDefaultAsync(fc => fc.FeedId == feedId && fc.CategoryId == categoryId);
    }

    public async Task InsertFeedCategoryAsync(FeedCategory feedCategory)
    {
        ArgumentNullException.ThrowIfNull(feedCategory);
        await _feedCategoryRepository.InsertAsync(feedCategory);
    }

    public async Task UpdateFeedCategoryAsync(FeedCategory feedCategory)
    {
        ArgumentNullException.ThrowIfNull(feedCategory);
        await _feedCategoryRepository.UpdateAsync(feedCategory);
    }

    public async Task DeleteFeedCategoryAsync(FeedCategory feedCategory)
    {
        ArgumentNullException.ThrowIfNull(feedCategory);
        await _feedCategoryRepository.DeleteAsync(feedCategory);
    }

    #endregion

    #region FeedProduct

    public async Task<FeedProduct?> GetFeedProductByIdAsync(int id)
    {
        if (id == 0)
            return null;

        return await _feedProductRepository.GetByIdAsync(id);
    }

    public async Task<IList<FeedProduct>> GetFeedProductsByFeedIdAsync(int feedId)
    {
        return await _feedProductRepository.Table
            .Where(fp => fp.FeedId == feedId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<FeedProduct?> GetFeedProductByFeedAndProductAsync(int feedId, int productId)
    {
        return await _feedProductRepository.Table
            .AsNoTracking()
            .FirstOrDefaultAsync(fp => fp.FeedId == feedId && fp.ProductId == productId);
    }

    public async Task InsertFeedProductAsync(FeedProduct feedProduct)
    {
        ArgumentNullException.ThrowIfNull(feedProduct);
        await _feedProductRepository.InsertAsync(feedProduct);
    }

    public async Task UpdateFeedProductAsync(FeedProduct feedProduct)
    {
        ArgumentNullException.ThrowIfNull(feedProduct);
        await _feedProductRepository.UpdateAsync(feedProduct);
    }

    public async Task DeleteFeedProductAsync(FeedProduct feedProduct)
    {
        ArgumentNullException.ThrowIfNull(feedProduct);
        await _feedProductRepository.DeleteAsync(feedProduct);
    }

    #endregion

    #region FeedRequirement

    public async Task<FeedRequirement?> GetFeedRequirementByIdAsync(int id)
    {
        if (id == 0)
            return null;

        return await _feedRequirementRepository.GetByIdAsync(id);
    }

    public async Task<IList<FeedRequirement>> GetFeedRequirementsByFeedIdAsync(int feedId)
    {
        return await _feedRequirementRepository.Table
            .Where(fr => fr.FeedId == feedId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task InsertFeedRequirementAsync(FeedRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(requirement);
        await _feedRequirementRepository.InsertAsync(requirement);
    }

    public async Task UpdateFeedRequirementAsync(FeedRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(requirement);
        await _feedRequirementRepository.UpdateAsync(requirement);
    }

    public async Task DeleteFeedRequirementAsync(FeedRequirement requirement)
    {
        ArgumentNullException.ThrowIfNull(requirement);
        await _feedRequirementRepository.DeleteAsync(requirement);
    }

    #endregion

    #region FeedAsin

    public async Task<FeedAsin?> GetFeedAsinByProductIdAsync(int productId)
    {
        return await _feedAsinRepository.Table
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.ProductId == productId);
    }

    public async Task InsertFeedAsinAsync(FeedAsin feedAsin)
    {
        ArgumentNullException.ThrowIfNull(feedAsin);
        await _feedAsinRepository.InsertAsync(feedAsin);
    }

    public async Task UpdateFeedAsinAsync(FeedAsin feedAsin)
    {
        ArgumentNullException.ThrowIfNull(feedAsin);
        await _feedAsinRepository.UpdateAsync(feedAsin);
    }

    public async Task DeleteFeedAsinAsync(FeedAsin feedAsin)
    {
        ArgumentNullException.ThrowIfNull(feedAsin);
        await _feedAsinRepository.DeleteAsync(feedAsin);
    }

    #endregion

    #region FeedEpid

    public async Task<FeedEpid?> GetFeedEpidByProductIdAsync(int productId)
    {
        return await _feedEpidRepository.Table
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.ProductId == productId);
    }

    public async Task InsertFeedEpidAsync(FeedEpid feedEpid)
    {
        ArgumentNullException.ThrowIfNull(feedEpid);
        await _feedEpidRepository.InsertAsync(feedEpid);
    }

    public async Task UpdateFeedEpidAsync(FeedEpid feedEpid)
    {
        ArgumentNullException.ThrowIfNull(feedEpid);
        await _feedEpidRepository.UpdateAsync(feedEpid);
    }

    public async Task DeleteFeedEpidAsync(FeedEpid feedEpid)
    {
        ArgumentNullException.ThrowIfNull(feedEpid);
        await _feedEpidRepository.DeleteAsync(feedEpid);
    }

    #endregion
}