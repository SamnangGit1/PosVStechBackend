using System.Net.Http.Json;

namespace Eletronic_Api.Service;

public interface ITelegramNotificationService
{
    Task<bool> SendLoginAlertAsync(string username, string ipAddress, string location, string mapUrl, string device, DateTime loginTime);
    Task<(string location, string mapUrl)> ResolveLocationAsync(string ipAddress);
    Task SendMessageAsync(string message);
    Task<bool> SendStockAlertAsync(string productName, decimal quantity, string? unit);
}

public sealed class TelegramNotificationService : ITelegramNotificationService
{
    private const string DefaultMapUrl = "https://maps.google.com/?q=0,0";
    private readonly string _botToken;
    private readonly string _securityChatId;
    private readonly string _stockBotToken;
    private readonly string _stockAlertChatId;
    private readonly HttpClient _httpClient;
    private readonly ILogger<TelegramNotificationService> _logger;

    public TelegramNotificationService(HttpClient httpClient, IConfiguration configuration, ILogger<TelegramNotificationService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _botToken = configuration["Telegram:BotToken"]?.Trim() ?? string.Empty;
        _securityChatId = configuration["Telegram:SecurityChatId"]?.Trim() ?? string.Empty;
        _stockBotToken = configuration["Telegram:StockBotToken"]?.Trim() ?? string.Empty;
        _stockAlertChatId = configuration["Telegram:StockAlertChatId"]?.Trim() ?? string.Empty;
    }

    public async Task<bool> SendLoginAlertAsync(string username, string ipAddress, string location, string mapUrl, string device, DateTime loginTime)
    {
        if (!HasConfiguration(_botToken, _securityChatId, "security"))
            return false;

        try
        {
            return await TrySendMessageAsync(
                FormatLoginMessage(username, ipAddress, location, mapUrl, device, loginTime),
                _botToken,
                _securityChatId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Telegram login alert");
            return false;
        }
    }

    public async Task<(string location, string mapUrl)> ResolveLocationAsync(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress) || ipAddress is "Unknown" or "::1" or "127.0.0.1")
            return ("Local Development", "https://maps.google.com/?q=11.5564,104.9282");

        try
        {
            var response = await _httpClient.GetAsync($"https://ipapi.co/{Uri.EscapeDataString(ipAddress)}/json/");
            if (!response.IsSuccessStatusCode)
                return ("Unknown", DefaultMapUrl);

            var payload = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
            if (payload is null)
                return ("Unknown", DefaultMapUrl);

            var location = new[] { GetValue(payload, "city"), GetValue(payload, "region"), GetValue(payload, "country_name") }
                .Where(value => !string.IsNullOrWhiteSpace(value));
            var locationText = location.Any() ? string.Join(", ", location) : "Unknown";
            var latitude = GetValue(payload, "latitude") ?? "0";
            var longitude = GetValue(payload, "longitude") ?? "0";
            return (locationText, $"https://maps.google.com/?q={latitude},{longitude}");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to resolve login location for {IpAddress}", ipAddress);
            return ("Unknown", DefaultMapUrl);
        }
    }

    public async Task SendMessageAsync(string message) => await TrySendMessageAsync(message, _botToken, _securityChatId);

    public Task<bool> SendStockAlertAsync(string productName, decimal quantity, string? unit)
    {
        if (!HasConfiguration(_stockBotToken, _stockAlertChatId, "stock"))
            return Task.FromResult(false);

        var status = quantity <= 0 ? "\u26D4 <b>Out of stock</b>" : "\u26A0\uFE0F <b>Low stock</b>";
        var message = $@"{status}
<b>Product:</b> {System.Net.WebUtility.HtmlEncode(productName)}
<b>Remaining:</b> {quantity:0.##} {System.Net.WebUtility.HtmlEncode(unit ?? string.Empty)}";
        return TrySendMessageAsync(message, _stockBotToken, _stockAlertChatId);
    }

    private bool HasConfiguration(string botToken, string chatId, string alertType)
    {
        if (!string.IsNullOrEmpty(botToken) && !string.IsNullOrEmpty(chatId))
            return true;

        _logger.LogWarning("Telegram {AlertType} bot token or chat ID is not configured; alert skipped", alertType);
        return false;
    }

    private async Task<bool> TrySendMessageAsync(string message, string botToken, string chatId)
    {
        if (!HasConfiguration(botToken, chatId, "message"))
            return false;

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"https://api.telegram.org/bot{botToken}/sendMessage",
                new { chat_id = chatId, text = message, parse_mode = "HTML", disable_web_page_preview = true });

            if (!response.IsSuccessStatusCode)
            {
                var details = await response.Content.ReadAsStringAsync();
                _logger.LogError("Telegram API returned {StatusCode}: {Details}", response.StatusCode, details);
                return false;
            }

            _logger.LogInformation("Telegram message sent successfully to chat {ChatId}", chatId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message to Telegram");
            return false;
        }
    }

    private static string? GetValue(IReadOnlyDictionary<string, object> payload, string key) =>
        payload.TryGetValue(key, out var value) ? value?.ToString() : null;

    private static string FormatLoginMessage(string username, string ipAddress, string location, string mapUrl, string device, DateTime loginTime)
    {
        var safeMapUrl = Uri.TryCreate(mapUrl, UriKind.Absolute, out var parsedMapUrl)
                         && (parsedMapUrl.Scheme == Uri.UriSchemeHttp || parsedMapUrl.Scheme == Uri.UriSchemeHttps)
            ? System.Net.WebUtility.HtmlEncode(mapUrl)
            : DefaultMapUrl;

        return $@"\U0001F512 <b>Successful Login</b>
<b>User:</b> <code>{System.Net.WebUtility.HtmlEncode(username)}</code>
<b>Time:</b> {loginTime:yyyy-MM-dd HH:mm:ss}
<b>IP Address:</b> <code>{System.Net.WebUtility.HtmlEncode(ipAddress)}</code>
<b>Location:</b> {System.Net.WebUtility.HtmlEncode(location)}
<b>Map:</b> <a href=""{safeMapUrl}"">View on Map</a>
<b>Device:</b> <code>{System.Net.WebUtility.HtmlEncode(device)}</code>";
    }
}
