using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelConnectBD.API.Services;
using TravelConnectBD.BLL.DTOs;
using TravelConnectBD.BLL.Interfaces;
using TravelConnectBD.DAL.Enums;

namespace TravelConnectBD.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PostsController : ControllerBase
{
    private readonly ISocialService _socialService;
    private readonly IFileStorageService _fileStorage;

    public PostsController(ISocialService socialService, IFileStorageService fileStorage)
    {
        _socialService = socialService;
        _fileStorage = fileStorage;
    }

    private int? TryGetCurrentUserId()
        => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole(UserRole.Admin.ToString());

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeed(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _socialService.GetFeedAsync(TryGetCurrentUserId(), page, pageSize, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{postId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPost(int postId, CancellationToken cancellationToken)
    {
        var result = await _socialService.GetPostByIdAsync(postId, TryGetCurrentUserId(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("user/{userId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetUserPosts(int userId, CancellationToken cancellationToken)
    {
        var result = await _socialService.GetUserPostsAsync(userId, TryGetCurrentUserId(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePost(
        [FromForm] string caption,
        [FromForm] List<IFormFile>? images,
        CancellationToken cancellationToken)
    {
        var imagePaths = new List<string>();
        if (images is not null)
        {
            foreach (var file in images)
            {
                var saved = await _fileStorage.SaveMediaAsync(file, "posts", cancellationToken);
                if (!saved.Success)
                {
                    return BadRequest(ServiceResult<PostDto>.Fail(saved.Error ?? "Media upload failed."));
                }
                if (saved.RelativePath is not null)
                {
                    imagePaths.Add(saved.RelativePath);
                }
            }
        }

        var result = await _socialService.CreatePostAsync(
            CurrentUserId,
            new CreatePostDto { Caption = caption, ImagePaths = imagePaths },
            cancellationToken);

        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{postId:int}")]
    public async Task<IActionResult> UpdatePost(
        int postId,
        [FromBody] UpdatePostDto request,
        CancellationToken cancellationToken)
    {
        var result = await _socialService.UpdatePostAsync(postId, CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{postId:int}")]
    public async Task<IActionResult> DeletePost(int postId, CancellationToken cancellationToken)
    {
        var result = await _socialService.DeletePostAsync(postId, CurrentUserId, IsAdmin, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{postId:int}/like")]
    public async Task<IActionResult> ToggleLike(
        int postId,
        [FromQuery] ReactionType reaction = ReactionType.Like,
        CancellationToken cancellationToken = default)
    {
        var result = await _socialService.ToggleLikeAsync(postId, CurrentUserId, reaction, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{postId:int}/comments")]
    public async Task<IActionResult> AddComment(
        int postId,
        [FromBody] CreateCommentDto request,
        CancellationToken cancellationToken)
    {
        var result = await _socialService.AddCommentAsync(postId, CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{postId:int}/comments/upload")]
    public async Task<IActionResult> AddCommentWithPhoto(
        int postId,
        [FromForm] string? commentText,
        [FromForm] int? parentCommentId,
        [FromForm] IFormFile? image,
        CancellationToken cancellationToken)
    {
        string? imagePath = null;
        if (image is not null && image.Length > 0)
        {
            var saved = await _fileStorage.SaveImageAsync(image, "comments", cancellationToken);
            if (!saved.Success)
            {
                return BadRequest(ServiceResult<CommentDto>.Fail(saved.Error ?? "Image upload failed."));
            }
            imagePath = saved.RelativePath;
        }

        var result = await _socialService.AddCommentAsync(postId, CurrentUserId, new CreateCommentDto
        {
            CommentText = commentText ?? string.Empty,
            ParentCommentId = parentCommentId,
            ImagePath = imagePath
        }, cancellationToken);

        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("comments/{commentId:int}")]
    public async Task<IActionResult> UpdateComment(
        int commentId,
        [FromBody] CreateCommentDto request,
        CancellationToken cancellationToken)
    {
        var result = await _socialService.UpdateCommentAsync(commentId, CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("comments/{commentId:int}")]
    public async Task<IActionResult> DeleteComment(int commentId, CancellationToken cancellationToken)
    {
        var result = await _socialService.DeleteCommentAsync(commentId, CurrentUserId, IsAdmin, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("reports")]
    public async Task<IActionResult> SubmitReport(
        [FromBody] CreateReportDto request,
        CancellationToken cancellationToken)
    {
        var result = await _socialService.SubmitReportAsync(CurrentUserId, request, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
