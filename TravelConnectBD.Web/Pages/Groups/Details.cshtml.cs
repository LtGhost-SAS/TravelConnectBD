using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.Web.Hubs;
using TravelConnectBD.Web.Models;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages.Groups;

public class DetailsModel : PageModel
{
    private readonly ApiClient _api;
    private readonly IHubContext<ChatHub> _hub;

    public DetailsModel(ApiClient api, IHubContext<ChatHub> hub)
    {
        _api = api;
        _hub = hub;
    }

    public GroupDto? Group { get; set; }
    public List<DestinationDto> Destinations { get; set; } = new();
    public List<GroupMessageDto> ChatMessages { get; set; } = new();

    public List<ChatLine> ChatLines => ChatMessages
        .OrderBy(m => m.SentAt)
        .Select(m => new ChatLine(m.GroupMessageId, m.SenderId, m.SenderName, m.Content, ChatLine.FormatTime(m.SentAt), m.SenderId == CurrentUserId))
        .ToList();
    public int? CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    public bool IsOwner => Group is not null && CurrentUserId == Group.CreatorId;
    public bool CanChat => User.Identity?.IsAuthenticated == true && Group is not null && (IsOwner || Group.CurrentUserStatus == TravelConnectBD.DAL.Enums.GroupMemberStatus.Approved);

    [BindProperty]
    public CreateGroupDto EditInput { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var destRes = await _api.GetAsync<List<DestinationDto>>("api/destinations");
        if (destRes.Success && destRes.Data is not null) Destinations = destRes.Data;

        var res = await _api.GetAsync<GroupDto>($"api/groups/{id}");
        if (!res.Success || res.Data is null)
        {
            TempData["StatusMessage"] = res.Message;
            return RedirectToPage("/Groups/Index");
        }

        Group = res.Data;
        EditInput = new CreateGroupDto
        {
            GroupName = Group.GroupName,
            Description = Group.Description,
            DestinationId = Group.DestinationId,
            TravelDate = Group.TravelDate,
            MaximumMembers = Group.MaximumMembers,
            PrivacyType = Group.PrivacyType,
            CoverImage = Group.CoverImage
        };
        if (CanChat)
        {
            var chatRes = await _api.GetAsync<List<GroupMessageDto>>($"api/groups/{id}/messages");
            if (chatRes.Success && chatRes.Data is not null) ChatMessages = chatRes.Data;
        }
        return Page();
    }

    public async Task<IActionResult> OnGetMessagesAsync(int id)
    {
        var chatRes = await _api.GetAsync<List<GroupMessageDto>>($"api/groups/{id}/messages");
        if (!chatRes.Success || chatRes.Data is null) return new JsonResult(new List<ChatLine>());
        ChatMessages = chatRes.Data;
        return new JsonResult(ChatLines);
    }

    // Used by chat.js so sending a message doesn't reload the page.
    public async Task<IActionResult> OnPostSendMessageAjaxAsync(int id, string content)
    {
        if (User.Identity?.IsAuthenticated != true) return new JsonResult(new { ok = false, error = "Sign in to send messages." });
        if (string.IsNullOrWhiteSpace(content)) return new JsonResult(new { ok = false, error = "Write a message first." });
        var res = await _api.PostAsync<GroupMessageDto>($"api/groups/{id}/messages", new SendGroupMessageDto { Content = content });
        if (res.Success && res.Data is not null)
        {
            await _hub.Clients.Group($"group:{id}").SendAsync("ReceiveGroupMessage", new
            {
                id = res.Data.GroupMessageId,
                groupId = id,
                senderId = res.Data.SenderId,
                sender = res.Data.SenderName,
                content = res.Data.Content,
                time = res.Data.SentAt.ToLocalTime().ToString("HH:mm")
            });
        }
        return new JsonResult(new { ok = res.Success, error = res.Success ? null : res.Message });
    }

    public async Task<IActionResult> OnPostSendMessageAsync(int id, string content)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.PostAsync<GroupMessageDto>($"api/groups/{id}/messages", new SendGroupMessageDto { Content = content });
        if (!res.Success) TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostJoinAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.PostAsync<bool>($"api/groups/{id}/join");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostLeaveAsync(int id)
    {
        var res = await _api.PostAsync<bool>($"api/groups/{id}/leave");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostHandleRequestAsync(int id, int memberUserId, bool approve)
    {
        var res = await _api.PostAsync<bool>($"api/groups/{id}/members/{memberUserId}/handle?approve={approve}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRemoveMemberAsync(int id, int memberUserId)
    {
        var res = await _api.DeleteAsync<bool>($"api/groups/{id}/members/{memberUserId}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostUpdateAsync(int id)
    {
        var res = await _api.PutAsync<GroupDto>($"api/groups/{id}", EditInput);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var res = await _api.DeleteAsync<bool>($"api/groups/{id}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage("/Groups/Index");
    }
}
