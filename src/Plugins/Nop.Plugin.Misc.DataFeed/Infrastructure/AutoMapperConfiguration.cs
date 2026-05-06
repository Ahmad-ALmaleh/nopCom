using AutoMapper;
using Nop.Core.Infrastructure.Mapper;
using Nop.Plugin.Misc.DataFeed.Domain;
using Nop.Plugin.Misc.DataFeed.Models.Feed;

namespace Nop.Plugin.Misc.DataFeed.Infrastructure;

public class AutoMapperConfiguration : Profile, IOrderedMapperProfile
{
    public AutoMapperConfiguration()
    {
        // FeedRecord
        CreateMap<FeedRecord, FeedRecordModel>().ReverseMap();

        // FeedCategory
        CreateMap<FeedCategory, FeedCategoryModel>().ReverseMap();

        // FeedProduct
        CreateMap<FeedProduct, FeedProductModel>().ReverseMap();

        // FeedRequirement
        CreateMap<FeedRequirement, FeedRequirementModel>().ReverseMap();

        // FeedAsin
        CreateMap<FeedAsin, FeedAsinModel>().ReverseMap();

        // FeedEpid
        CreateMap<FeedEpid, FeedEpidModel>().ReverseMap();
    }

    public int Order => 1;
}