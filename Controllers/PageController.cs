using FacebookPageAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace FacebookPageAPI.Controllers
{
    [ApiController]
    [Route("api/page")]
    public class PageController : ControllerBase
    {
        private readonly IFacebookService _facebookService;

        public PageController(IFacebookService facebookService)
        {
            _facebookService = facebookService;
        }

        [HttpGet("{pageId}")]
        public async Task<IActionResult> GetPageInfo(string pageId)
        {
            try
            {
                var result = await _facebookService.GetPageInfoAsync(pageId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{pageId}/posts")]
        public async Task<IActionResult> GetPosts(string pageId)
        {
            try
            {
                var result = await _facebookService.GetPagePostsAsync(pageId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{pageId}/posts")]
        public async Task<IActionResult> CreatePost(string pageId, [FromBody] PostRequest request)
        {
            try
            {
                var postId = await _facebookService.CreatePostAsync(pageId, request.Message);
                return Ok(new { PostId = postId });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("post/{postId}")]
        public async Task<IActionResult> DeletePost(string postId)
        {
            try
            {
                var success = await _facebookService.DeletePostAsync(postId);
                return success ? Ok("Post deleted successfully") : BadRequest("Failed to delete post");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("post/{postId}/comments")]
        public async Task<IActionResult> GetComments(string postId)
        {
            try
            {
                var result = await _facebookService.GetPostCommentsAsync(postId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("post/{postId}/likes")]
        public async Task<IActionResult> GetLikes(string postId)
        {
            try
            {
                var count = await _facebookService.GetPostLikesCountAsync(postId);
                return Ok(new { LikesCount = count });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{pageId}/insights")]
        public async Task<IActionResult> GetInsights(string pageId)
        {
            try
            {
                var result = await _facebookService.GetPageInsightsAsync(pageId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class PostRequest
    {
        public string Message { get; set; }
    }
}
