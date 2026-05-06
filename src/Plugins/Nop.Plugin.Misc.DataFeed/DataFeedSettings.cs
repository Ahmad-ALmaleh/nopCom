using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.DataFeed;

public class DataFeedSettings : ISettings
{
    // إعدادات الصور
    public bool UseExternalPictureService { get; set; }
    public bool EnableCdnForPictures { get; set; }
    public bool UseLoadBalancer { get; set; }

    // إعدادات التشغيل
    public bool UseTaskLocker { get; set; }
    public int? TaskRunTimeout { get; set; }
    public bool RunWithoutNopCommerceTaskManager { get; set; }
    public bool AddFeedManagerPanelOnProductCategoryPages { get; set; }

    // إعدادات التسجيل والترخيص
    public bool EnableDebugging { get; set; }
    public string? WebsiteAddress { get; set; }
    public string? SerialNumber { get; set; }
}