using FluentFTP;
using FluentFTP.Helpers;
using Microsoft.Extensions.Logging;
using Renci.SshNet;

namespace Nop.Plugin.Misc.DataFeed.Services;

public class FtpService : IFtpService
{
    #region Fields

    private readonly ILogger<FtpService> _logger;

    #endregion

    #region Constructor

    public FtpService(ILogger<FtpService> logger)
    {
        _logger = logger;
    }

    #endregion

    #region Methods

    public async Task<bool> UploadFileAsync(string localFilePath, FtpSettings settings)
    {
        if (!settings.Enabled)
            return false;

        if (!File.Exists(localFilePath))
        {
            _logger.LogError("DataFeed FTP: Local file not found: {FilePath}", localFilePath);
            return false;
        }

        try
        {
            return settings.Protocol.ToUpperInvariant() switch
            {
                "SFTP" => await UploadViaSftpAsync(localFilePath, settings),
                "FTPS" => await UploadViaFtpsAsync(localFilePath, settings),
                _ => await UploadViaFtpAsync(localFilePath, settings)
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DataFeed FTP: Upload failed for {FilePath}", localFilePath);
            return false;
        }
    }

    #endregion

    #region Utilities

    private async Task<bool> UploadViaFtpAsync(string localFilePath, FtpSettings settings)
    {
        var config = new FtpConfig
        {
            DataConnectionType = settings.PassiveMode
                ? FtpDataConnectionType.PASV
                : FtpDataConnectionType.PORT
        };

        using var client = new AsyncFtpClient(settings.Host, settings.UserName, settings.Password, settings.Port, config);

        await client.Connect();

        var remoteFilePath = Path.Combine(settings.RemotePath, Path.GetFileName(localFilePath))
            .Replace("\\", "/");

        var result = await client.UploadFile(localFilePath, remoteFilePath, FtpRemoteExists.Overwrite, true);

        await client.Disconnect();

        return result.IsSuccess();
    }

    private async Task<bool> UploadViaFtpsAsync(string localFilePath, FtpSettings settings)
    {
        var config = new FtpConfig
        {
            EncryptionMode = FtpEncryptionMode.Explicit,
            DataConnectionType = settings.PassiveMode
                ? FtpDataConnectionType.PASV
                : FtpDataConnectionType.PORT,
            ValidateAnyCertificate = true
        };

        using var client = new AsyncFtpClient(settings.Host, settings.UserName, settings.Password, settings.Port, config);

        await client.Connect();

        var remoteFilePath = Path.Combine(settings.RemotePath, Path.GetFileName(localFilePath))
            .Replace("\\", "/");

        var result = await client.UploadFile(localFilePath, remoteFilePath, FtpRemoteExists.Overwrite, true);

        await client.Disconnect();

        return result.IsSuccess();
    }

    private async Task<bool> UploadViaSftpAsync(string localFilePath, FtpSettings settings)
    {
        var connectionInfo = new ConnectionInfo(
            settings.Host,
            settings.Port == 21 ? 22 : settings.Port,
            settings.UserName,
            new PasswordAuthenticationMethod(settings.UserName, settings.Password));

        using var client = new SftpClient(connectionInfo);

        client.Connect();

        var remoteFilePath = Path.Combine(settings.RemotePath, Path.GetFileName(localFilePath))
            .Replace("\\", "/");

        await using var fileStream = File.OpenRead(localFilePath);

        await Task.Run(() => client.UploadFile(fileStream, remoteFilePath, true));

        client.Disconnect();

        return true;
    }

    #endregion
}