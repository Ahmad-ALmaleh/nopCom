namespace Nop.Plugin.Misc.DataFeed.Services;

public interface IFtpService
{
    Task<bool> UploadFileAsync(string localFilePath, FtpSettings settings);
}

public class FtpSettings
{
    public bool Enabled { get; set; }
    public string Protocol { get; set; } = "FTP";
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 21;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool PassiveMode { get; set; }
    public string RemotePath { get; set; } = "/";
}