using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Plugin.Misc.HelloWorld.Models;

namespace Nop.Plugin.Misc.HelloWorld.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
[AutoValidateAntiforgeryToken]
public class HelloWorldController : BasePluginController
{
    public IActionResult Index()
    {
        var model = new HelloWorldModel
        {
            Message = "مرحباً بالعالم! 🎉 Plugin يعمل بنجاح."
        };

        return View("~/Plugins/Misc.HelloWorld/Views/Index.cshtml", model);
    }
}