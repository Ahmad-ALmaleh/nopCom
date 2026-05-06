using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.Misc.DataFeed.Infrastructure;

public class RouteProvider : IRouteProvider
{
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        // Feeds List
        endpointRouteBuilder.MapControllerRoute(
            name: "DataFeed.FeedList",
            pattern: "Admin/Feeds/List",
            defaults: new { controller = "DataFeed", action = "List", area = "Admin" });

        // Feed Create
        endpointRouteBuilder.MapControllerRoute(
            name: "DataFeed.FeedCreate",
            pattern: "Admin/Feeds/Create",
            defaults: new { controller = "DataFeed", action = "Create", area = "Admin" });

        // Feed Edit
        endpointRouteBuilder.MapControllerRoute(
            name: "DataFeed.FeedEdit",
            pattern: "Admin/Feeds/Edit/{id:int}",
            defaults: new { controller = "DataFeed", action = "Edit", area = "Admin" });

        // Feed Delete
        endpointRouteBuilder.MapControllerRoute(
            name: "DataFeed.FeedDelete",
            pattern: "Admin/Feeds/Delete/{id:int}",
            defaults: new { controller = "DataFeed", action = "Delete", area = "Admin" });

        // Feed Generate
        endpointRouteBuilder.MapControllerRoute(
            name: "DataFeed.FeedGenerate",
            pattern: "Admin/Feeds/Generate/{id:int}",
            defaults: new { controller = "DataFeed", action = "Generate", area = "Admin" });

        // Configure
        endpointRouteBuilder.MapControllerRoute(
            name: "DataFeed.Configure",
            pattern: "Admin/DataFeedSettings/Configure",
            defaults: new { controller = "DataFeedSettings", action = "Configure", area = "Admin" });
    }

    public int Priority => 0;
}