using FacebookPageAPI.Models;
using Newtonsoft.Json;
using System.Text;

namespace FacebookPageAPI.Services
{
    public interface IFacebookService
    {
        Task<FacebookPageInfo> GetPageInfoAsync(string pageId);
        Task<List<FacebookPost>> GetPagePostsAsync(string pageId);
        Task<string> CreatePostAsync(string pageId, string message);
        Task<bool> DeletePostAsync(string postId);
        Task<List<FacebookComment>> GetPostCommentsAsync(string postId);
        Task<int> GetPostLikesCountAsync(string postId);
        Task<List<FacebookInsight>> GetPageInsightsAsync(string pageId);
    }

    public class FacebookService : IFacebookService
    {
        private readonly HttpClient _httpClient;
        private readonly string _accessToken;
        private readonly string _baseUrl = "https://graph.facebook.com/v21.0/";

        public FacebookService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _accessToken = configuration["Facebook:PageAccessToken"] ?? throw new ArgumentNullException("Facebook:PageAccessToken is missing in configuration.");
        }

        public async Task<FacebookPageInfo> GetPageInfoAsync(string pageId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}{pageId}?fields=id,name,about,fan_count&access_token={_accessToken}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<FacebookPageInfo>(content);
        }

        public async Task<List<FacebookPost>> GetPagePostsAsync(string pageId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}{pageId}/feed?access_token={_accessToken}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<FacebookDataResponse<FacebookPost>>(content);
            return result.Data;
        }

        public async Task<string> CreatePostAsync(string pageId, string message)
        {
            var content = new StringContent(JsonConvert.SerializeObject(new { message }), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}{pageId}/feed?access_token={_accessToken}", content);
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(responseString);
            return result.id;
        }

        public async Task<bool> DeletePostAsync(string postId)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}{postId}?access_token={_accessToken}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<FacebookComment>> GetPostCommentsAsync(string postId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}{postId}/comments?access_token={_accessToken}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<FacebookDataResponse<FacebookComment>>(content);
            return result.Data;
        }

        public async Task<int> GetPostLikesCountAsync(string postId)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}{postId}/likes?summary=true&access_token={_accessToken}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<FacebookLikesResponse>(content);
            return result.Summary?.TotalCount ?? 0;
        }

        public async Task<List<FacebookInsight>> GetPageInsightsAsync(string pageId)
        {
            // Fetch some common insights: page_impressions, page_post_engagements
            var metrics = "page_impressions,page_post_engagements";
            var response = await _httpClient.GetAsync($"{_baseUrl}{pageId}/insights?metric={metrics}&access_token={_accessToken}");
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<FacebookDataResponse<FacebookInsight>>(content);
            return result.Data;
        }
    }
}
