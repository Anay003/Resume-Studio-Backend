namespace Resume_Studio.AI.Models
{
    public class NvidiaOptions
    {
        public string ApiKey { get; set; } = string.Empty;
        public string BaseUrl { get; set; } = "https://integrate.api.nvidia.com/v1";
        public string ChatModel { get; set; } = "nvidia/llama-3.3-nemotron-super-49b-v1.5";
        public string OcrModel { get; set; } = "nvidia/nemotron-ocr-v2";
    }
}
