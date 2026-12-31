using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.DAL.Enums;
using TravelConnectBD.Web.Services;

namespace TravelConnectBD.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ApiClient _api;

    public IndexModel(ApiClient api) => _api = api;

    public List<PostDto> Posts { get; set; } = new();
    public List<DestinationDto> Destinations { get; set; } = new();
    public Dictionary<int, string> RelationshipByUser { get; set; } = new();
    public int? CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    public string ApiBaseUrl => _api.ApiBaseUrl;

    public async Task OnGetAsync()
    {
        var places = await _api.GetAsync<List<DestinationDto>>("api/destinations");
        if (places.Success && places.Data is not null)
        {
            Destinations = places.Data;
        }

        // The feed API needs a signed-in user, so guests see an invitation instead.
        if (User.Identity?.IsAuthenticated != true) return;

        var res = await _api.GetAsync<List<PostDto>>("api/posts");
        if (res.Success && res.Data is not null)
        {
            Posts = res.Data;
        }

        if (User.IsInRole(nameof(UserRole.Tourist)))
        {
            var dir = await _api.GetAsync<List<TouristDirectoryDto>>("api/friends/tourists");
            if (dir.Success && dir.Data is not null)
            {
                RelationshipByUser = dir.Data.ToDictionary(t => t.UserId, t => t.RelationshipStatus);
            }
        }
    }

    public async Task<IActionResult> OnPostUpdatePostAsync(int postId, string caption)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.PutAsync<PostDto>($"api/posts/{postId}", new UpdatePostDto { Caption = caption ?? string.Empty });
        TempData["StatusMessage"] = res.Success ? "Post updated." : res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateCommentAsync(int commentId, string commentText)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.PutAsync<CommentDto>($"api/posts/comments/{commentId}", new CreateCommentDto { CommentText = commentText ?? string.Empty });
        TempData["StatusMessage"] = res.Success ? "Comment updated." : res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCreatePostAsync(string caption, List<IFormFile>? images)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(caption ?? string.Empty), "caption");
        if (images is not null)
        {
            foreach (var file in images)
            {
                if (file.Length > 0)
                {
                    content.Add(new StreamContent(file.OpenReadStream()), "images", file.FileName);
                }
            }
        }

        var res = await _api.PostMultipartAsync<PostDto>("api/posts", content);
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleLikeAsync(int postId, ReactionType reaction = ReactionType.Like)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        await _api.PostAsync<LikeToggleResultDto>($"api/posts/{postId}/like?reaction={reaction}");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddPartnerAsync(int targetUserId)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.PostAsync<bool>($"api/friends/requests/{targetUserId}", new { });
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddCommentAsync(int postId, string? commentText, int? parentCommentId, IFormFile? image)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        if (image is not null && image.Length > 0)
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(commentText ?? string.Empty), "commentText");
            if (parentCommentId.HasValue)
                content.Add(new StringContent(parentCommentId.Value.ToString()), "parentCommentId");
            content.Add(new StreamContent(image.OpenReadStream()), "image", image.FileName);
            await _api.PostMultipartAsync<CommentDto>($"api/posts/{postId}/comments/upload", content);
        }
        else
        {
            await _api.PostAsync<CommentDto>($"api/posts/{postId}/comments", new CreateCommentDto { CommentText = commentText ?? string.Empty, ParentCommentId = parentCommentId });
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeletePostAsync(int postId)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.DeleteAsync<bool>($"api/posts/{postId}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteCommentAsync(int commentId)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.DeleteAsync<bool>($"api/posts/comments/{commentId}");
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostReportAsync(int postId, string reason)
    {
        if (User.Identity?.IsAuthenticated != true) return RedirectToPage("/Account/Login");
        var res = await _api.PostAsync<bool>("api/posts/reports", new CreateReportDto
        {
            TargetType = ReportTargetType.Post,
            TargetId = postId,
            Reason = string.IsNullOrWhiteSpace(reason) ? "Reported from feed" : reason
        });
        TempData["StatusMessage"] = res.Message;
        return RedirectToPage();
    }
}
