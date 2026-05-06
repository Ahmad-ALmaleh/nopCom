using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.Misc.DataFeed.Domain;

namespace Nop.Plugin.Misc.DataFeed.Data.Migrations;

[NopMigration("2026/05/05 00:00:00", "Misc.DataFeed schema", MigrationProcessType.Installation)]
public class SchemaMigration : AutoReversingMigration
{
    public override void Up()
    {
        Create.TableFor<FeedRecord>();
        Create.TableFor<FeedCategory>();
        Create.TableFor<FeedProduct>();
        Create.TableFor<FeedRequirement>();
        Create.TableFor<FeedAsin>();
        Create.TableFor<FeedEpid>();
    }
}