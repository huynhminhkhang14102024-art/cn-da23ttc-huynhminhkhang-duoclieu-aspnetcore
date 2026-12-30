using System.Net;
using System.Net.Mail;

namespace DuocLieuMVC.Services;

public sealed class AccountEmailSender(IConfiguration config, IWebHostEnvironment environment)
{
    private bool UsePickup => environment.IsDevelopment() && config.GetValue<bool>("AccountEmail:DevelopmentPickup");
    private string? Host => config["AccountEmail:SmtpHost"];
    private string? From => config["AccountEmail:From"];
    private Uri? PublicUrl => Uri.TryCreate(config["AccountEmail:PublicUrl"], UriKind.Absolute, out var url) ? url : null;

    public bool Enabled => PublicUrl is { } url
        && (url.Scheme == Uri.UriSchemeHttps || (environment.IsDevelopment() && url.IsLoopback && url.Scheme == Uri.UriSchemeHttp))
        && !string.IsNullOrWhiteSpace(From) && (UsePickup || !string.IsNullOrWhiteSpace(Host));

    public async Task SendLinkAsync(string recipient, string subject, string localPath, CancellationToken cancellationToken)
    {
        if (!Enabled || !localPath.StartsWith('/') || localPath.StartsWith("//", StringComparison.Ordinal))
            throw new InvalidOperationException("Chưa cấu hình email tài khoản hoặc đường dẫn không hợp lệ.");

        var link = new Uri(PublicUrl!, localPath);
        using var message = new MailMessage(From!, recipient, subject,
            $"Mở liên kết sau để hoàn tất yêu cầu trên Thư viện Dược liệu:\r\n\r\n{link}\r\n\r\nNếu bạn không gửi yêu cầu này, hãy bỏ qua email.");
        using var smtp = new SmtpClient(Host ?? "localhost", config.GetValue("AccountEmail:SmtpPort", 587));
        if (UsePickup)
        {
            var directory = Path.Combine(environment.ContentRootPath, "App_Data", "mail");
            Directory.CreateDirectory(directory);
            smtp.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
            smtp.PickupDirectoryLocation = directory;
        }
        else
        {
            smtp.EnableSsl = true;
            var username = config["AccountEmail:SmtpUser"];
            if (!string.IsNullOrWhiteSpace(username))
                smtp.Credentials = new NetworkCredential(username, config["AccountEmail:SmtpPassword"]);
        }
        await smtp.SendMailAsync(message, cancellationToken);
    }
}
