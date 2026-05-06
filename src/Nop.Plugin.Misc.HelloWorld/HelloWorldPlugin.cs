using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Framework.Menu;

namespace Nop.Plugin.Misc.HelloWorld;

public class HelloWorldPlugin : BasePlugin, IAdminMenuPlugin
{
    private readonly ILocalizationService _localizationService;

    public HelloWorldPlugin(ILocalizationService localizationService)
    {
        _localizationService = localizationService;
    }

    public Task ManageSiteMapAsync(AdminMenuItem rootNode)
    {
        var menuItem = new AdminMenuItem
        {
            SystemName = "HelloWorld",
            Title = "Hello World",
            IconClass = "far fa-dot-circle",
            Visible = true,
            Url = "/Admin/HelloWorld/Index"
        };

        var pluginNode = rootNode.ChildNodes
            .FirstOrDefault(x => x.SystemName == "Third party plugins");

        if (pluginNode != null)
            pluginNode.ChildNodes.Add(menuItem);
        else
            rootNode.ChildNodes.Add(menuItem);

        return Task.CompletedTask;
    }

    public override async Task InstallAsync()
    {
        await _localizationService.AddOrUpdateLocaleResourceAsync(
            new Dictionary<string, string>
            {
                ["Plugins.Misc.HelloWorld.Title"] = "Hello World Plugin"
            });

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.Misc.HelloWorld");
        await base.UninstallAsync();
    }
}