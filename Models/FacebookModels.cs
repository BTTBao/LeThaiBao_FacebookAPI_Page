using Newtonsoft.Json;

namespace FacebookPageAPI.Models
{
    public class FacebookPageInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string About { get; set; }
        public int FanCount { get; set; }
    }

    public class FacebookPost
    {
        public string Id { get; set; }
        public string Message { get; set; }
        [JsonProperty("created_time")]
        public DateTime CreatedTime { get; set; }
    }

    public class FacebookComment
    {
        public string Id { get; set; }
        public string Message { get; set; }
        [JsonProperty("created_time")]
        public DateTime CreatedTime { get; set; }
    }

    public class FacebookLikesSummary
    {
        public int TotalCount { get; set; }
    }

    public class FacebookLikesResponse
    {
        [JsonProperty("summary")]
        public SummaryInfo Summary { get; set; }

        public class SummaryInfo
        {
            [JsonProperty("total_count")]
            public int TotalCount { get; set; }
        }
    }

    public class FacebookDataResponse<T>
    {
        public List<T> Data { get; set; }
    }

    public class FacebookInsight
    {
        public string Name { get; set; }
        public string Period { get; set; }
        public List<InsightValue> Values { get; set; }
    }

    public class InsightValue
    {
        public object Value { get; set; }
        [JsonProperty("end_time")]
        public DateTime EndTime { get; set; }
    }
}
