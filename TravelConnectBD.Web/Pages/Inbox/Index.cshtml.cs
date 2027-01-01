using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Hubs;
using TravelConnectBD.Web.Models;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Inbox;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApiClient _api;
    private readonly IHubContext<ChatHub> _hub;

    public IndexModel(ApiClient api, IHubContext<ChatHub> hub)
    {
        _api = api;
        _hub = hub;
    }

    public string ApiBaseUrl => _api.ApiBaseUrl;

    public List<ConversationSummaryDto> Friends { get; set; } = new();
    public List<FriendRequestDto> PendingRequests { get; set; } = new();
    public List<TouristDirectoryDto> Tourists { get; set; } = new();
    public List<ChatMessageDto> Messages { get; set; } = new();
    public ConversationSummaryDto? ActiveFriend => ActiveFriendId.HasValue ? Friends.FirstOrDefault(f => f.FriendUserId == ActiveFriendId.Value) : null;

    public List<ChatLine> Lines => Messages
        .OrderBy(m => m.SentAt)
        .Select(m => new ChatLine(m.MessageId, m.SenderId, m.SenderName, m.Content, ChatLine.FormatTime(m.SentAt), m.SenderId == CurrentUserId))
        .ToList();
    public int? ActiveFriendId { get; set; }
    public string? ActiveFriendName { get; set; }
    public string? Search { get; set; }
    public int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public async Task OnGetAsync(int? friendId, string? search)
    {
        Search = search;
        ActiveFriendId = friendId;

        var friendsRes = await _api.GetAsync<List<ConversationSummaryDto>>("api/inbox/conversations");
        if (friendsRes.Success && friendsRes.Data is not null) Friends = friendsRes.Data;

        var reqRes = await _api.GetAsync<List<FriendRequestDto>>("api/friends/requests");
        if (reqRes.Success && reqRes.Data is not null) PendingRequests = reqRes.Data;

        if (!string.IsNullOrWhiteSpace(search))
        {
            var tRes = await _api.GetAsync<List<TouristDirectoryDto>>($"api/friends/tourists?search={Uri.EscapeDataString(search)}");
            if (tRes.Success && tRes.Data is not null) Tourists = tRes.Data;
        }

        if (ActiveFriendId.HasValue)
        {
            ActiveFriendName = Friends.FirstOrDefault(f => f.FriendUserId == ActiveFriendId.Value)?.FullName;
            await _api.PostAsync<int>($"api/inbox/messages/{ActiveFriendId.Value}/read", new { });
            var msgRes = await _api.GetAsync<List<ChatMessageDto>>($"api/inbox/messages/{ActiveFriendId.Value}");
            if (msgRes.Success && msgRes.Data is not null) Messages = msgRes.Data;
        }
    }

    public async Task<IActionResult> OnGetMessagesAsync(int friendId)
    {
        var msgRes = await _api.GetAsync<List<ChatMessageDto>>($"api/inbox/messages/{friendId}");
        if (!msgRes.Success || msgRes.Data is null) return new JsonResult(new List<ChatLine>());
        await _api.PostAsync<int>($"api/inbox/messages/{friendId}/read", new { });
        Messages = msgRes.Data;
        return new JsonResult(Lines);
    }

    // Used by chat.js so sending a message doesn't reload the page.
    public async Task<IActionResult> OnPostSendMessageAjaxAsync(int friendId, string content)
    {
        if (string.IsNullOrWhiteSpace(content)) return new JsonResult(new { ok = false, error = "Write a message first." });
        var res = await _api.PostAsync<ChatMessageDto>("api/inbox/messages", new SendMessageDto { ReceiverId = friendId, Content = content });
        if (res.Success && res.Data is not null)
        {
            await BroadcastDirectMessageAsync(friendId, res.Data);
        }
        return new JsonResult(new { ok = res.Success, error = res.Success ? null : res.Message });
    }

    public async Task<IActionResult> OnPostSendRequestAsync(int targetUserId, string? search)
    {
        var res = await _api.PostAsync<bool>($"api/friends/requests/{targetUserId}", new { });
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { search });
    }

    public async Task<IActionResult> OnPostRespondAsync(int friendshipId, bool accept)
    {
        var res = await _api.PostAsync<bool>($"api/friends/requests/{friendshipId}/respond?accept={accept.ToString().ToLower()}", new { });
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSendMessageAsync(int friendId, string content)
    {
        var res = await _api.PostAsync<ChatMessageDto>("api/inbox/messages", new SendMessageDto
        {
            ReceiverId = friendId,
            Content = content
        });
        if (res.Success && res.Data is not null)
        {
            await BroadcastDirectMessageAsync(friendId, res.Data);
        }
        else if (!res.Success)
        {
            TempData["StatusMessage"] = res.Message;
        }
        return RedirectToPage(new { friendId });
    }

    private async Task BroadcastDirectMessageAsync(int friendId, ChatMessageDto msg)
    {
        var payload = new
        {
            id = msg.MessageId,
            senderId = msg.SenderId,
            receiverId = msg.ReceiverId,
            sender = msg.SenderName,
            content = msg.Content,
            time = msg.SentAt.ToLocalTime().ToString("HH:mm")
        };

        await _hub.Clients.Group($"user:{friendId}").SendAsync("ReceiveDirectMessage", payload);
        await _hub.Clients.Group($"user:{CurrentUserId}").SendAsync("ReceiveDirectMessage", payload);

        var preview = msg.Content.Length > 80 ? msg.Content[..80] + "…" : msg.Content;
        await _hub.Clients.Group($"user:{friendId}").SendAsync("ReceiveNotification", new
        {
            title = $"New message from {msg.SenderName}",
            message = preview,
            url = $"/Inbox?friendId={CurrentUserId}",
            senderId = CurrentUserId
        });
    }
}
