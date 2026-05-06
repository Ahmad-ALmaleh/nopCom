using Nop.Core;

namespace Nop.Plugin.Misc.DataFeed.Domain;

public class FeedRequirement : BaseEntity
{
    public string? RequirementCategory { get; set; }
    public string? RequirementProperty { get; set; }
    public string? RequirementOperator { get; set; }
    public string? RequirementValue { get; set; }
    public int FeedId { get; set; }
    public int? ParentId { get; set; }
    public int? InteractionTypeId { get; set; }
    public bool IsGroup { get; set; }
}