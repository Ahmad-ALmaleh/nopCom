using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Services.Plugins;

namespace Nop.Plugin.Misc.MyFirstPlugin
{
    public class MyFirstPlugin : BasePlugin
    {
        public override async Task InstallAsync()
        {
            // الكود الذي سيعمل عند الضغط على Install في لوحة التحكم
            await base.InstallAsync();
        }

        public override async Task UninstallAsync()
        {
            // الكود الذي سيعمل عند حذف الإضافة
            await base.UninstallAsync();
        }
    }
}
