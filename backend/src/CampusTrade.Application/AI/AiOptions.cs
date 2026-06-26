using Microsoft.Extensions.Options;

namespace CampusTrade.Application.AI;

public class AiOptions
{
    public const string SectionName = "AI";
    
    public bool Enabled { get; set; } = true;
    public string ApiKey { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
    /// <summary>OpenAI 兼容接口的模型名，如 gpt-3.5-turbo、deepseek-chat</summary>
    public string ChatModel { get; set; } = "gpt-3.5-turbo";
    /// <summary>客服是否优先调用大模型；未配置有效 Key 时自动回退规则引擎</summary>
    public bool SupportUseLlm { get; set; } = false;
}

public interface IAiReviewService
{
    Task<AiReviewResult> AnalyzeImageAsync(string imageUrl, ProductAiContext? context = null);
    Task<AiReviewResult> AnalyzeTextAsync(string text);
    Task<AiReviewResult> ReviewProductAsync(string title, string description, List<string> imageUrls);
    Task<string> GenerateProductDescriptionAsync(ProductAiContext context);
}

public class ProductAiContext
{
    public string? Title { get; set; }
    public string? CategoryName { get; set; }
    public string? Condition { get; set; }
    public decimal? Price { get; set; }
    public string? ImageUrl { get; set; }
}

public class AiReviewResult
{
    public bool Approved { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new List<string>();
    public string GeneratedDescription { get; set; } = string.Empty;
    public List<string> Issues { get; set; } = new List<string>();
}

public class MockAiReviewService : IAiReviewService
{
    private readonly AiOptions _options;
    private readonly Random _random = new Random();

    public MockAiReviewService(IOptions<AiOptions> options)
    {
        _options = options.Value;
    }

    public Task<AiReviewResult> AnalyzeImageAsync(string imageUrl, ProductAiContext? context = null)
    {
        var description = GenerateProductDescription(context ?? new ProductAiContext { ImageUrl = imageUrl });
        var result = new AiReviewResult
        {
            Approved = true,
            Tags = BuildTags(context),
            Message = "AI 审核通过",
            GeneratedDescription = description,
        };

        return Task.FromResult(result);
    }

    public Task<AiReviewResult> AnalyzeTextAsync(string text)
    {
        var issues = new List<string>();
        
        var sensitiveWords = new[] { "色情", "暴力", "赌博", "毒品", "违法", "枪支", "管制", "作弊", "代考", "论文代写" };
        foreach (var word in sensitiveWords)
        {
            if (text.Contains(word))
            {
                issues.Add($"包含敏感词: {word}");
            }
        }

        if (text.Length < 10)
        {
            issues.Add("描述内容过于简短");
        }

        if (text.Length > 2000)
        {
            issues.Add("描述内容过长");
        }

        var result = new AiReviewResult
        {
            Approved = issues.Count == 0,
            Message = issues.Count == 0 ? "文本审核通过" : "文本审核未通过",
            Issues = issues
        };

        return Task.FromResult(result);
    }

    public async Task<AiReviewResult> ReviewProductAsync(string title, string description, List<string> imageUrls)
    {
        var textResult = await AnalyzeTextAsync(description);
        var issues = new List<string>(textResult.Issues);
        var allTags = new List<string>();
        var descriptions = new List<string>();

        foreach (var url in imageUrls.Take(3))
        {
            var imageResult = await AnalyzeImageAsync(url, new ProductAiContext
            {
                Title = title,
                ImageUrl = url,
            });
            allTags.AddRange(imageResult.Tags);
            descriptions.Add(imageResult.GeneratedDescription);
            if (!imageResult.Approved)
            {
                issues.AddRange(imageResult.Issues);
            }
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            issues.Add("商品标题不能为空");
        }

        var finalResult = new AiReviewResult
        {
            Approved = issues.Count == 0,
            Tags = allTags.Distinct().ToList(),
            Message = issues.Count == 0 ? "AI审核通过" : "AI审核未通过",
            GeneratedDescription = string.Join(" ", descriptions),
            Issues = issues
        };

        return finalResult;
    }

    public Task<string> GenerateProductDescriptionAsync(ProductAiContext context) =>
        Task.FromResult(GenerateProductDescription(context));

    private static List<string> BuildTags(ProductAiContext? context)
    {
        var tags = new List<string>();
        if (!string.IsNullOrWhiteSpace(context?.CategoryName))
            tags.Add(context.CategoryName.Trim());
        if (!string.IsNullOrWhiteSpace(context?.Condition))
            tags.Add(context.Condition.Trim());
        if (tags.Count == 0)
            tags.Add("闲置好物");
        tags.Add("图片清晰");
        return tags;
    }

    private static string GenerateProductDescription(ProductAiContext? context)
    {
        context ??= new ProductAiContext();
        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(context.Title))
            parts.Add($"出售二手《{context.Title.Trim()}》");
        else
            parts.Add("出售闲置好物");

        if (!string.IsNullOrWhiteSpace(context.CategoryName))
            parts.Add($"分类：{context.CategoryName.Trim()}");

        if (!string.IsNullOrWhiteSpace(context.Condition))
            parts.Add($"成色：{context.Condition.Trim()}");

        if (context.Price is > 0)
            parts.Add($"标价 ¥{context.Price.Value:F2}");

        parts.Add("校内面交，欢迎私信了解详情");
        return string.Join("，", parts) + "。";
    }

    private string GenerateDescription(List<string> tags)
    {
        var templates = new[]
        {
            "这是一款{0}，状态为{1}。",
            "商品为{0}，{1}，适合学生使用。",
            "{0}，{1}，品质保证。",
            "出售{0}，{1}，价格实惠。"
        };
        
        var template = templates[_random.Next(templates.Length)];
        return string.Format(template, tags.FirstOrDefault() ?? "商品", tags.Skip(1).FirstOrDefault() ?? "良好状态");
    }
}