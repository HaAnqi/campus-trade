using Microsoft.Extensions.Options;

namespace CampusTrade.Application.AI;

public class AiOptions
{
    public const string SectionName = "AI";
    
    public bool Enabled { get; set; } = true;
    public string ApiKey { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty;
}

public interface IAiReviewService
{
    Task<AiReviewResult> AnalyzeImageAsync(string imageUrl);
    Task<AiReviewResult> AnalyzeTextAsync(string text);
    Task<AiReviewResult> ReviewProductAsync(string title, string description, List<string> imageUrls);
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

    public Task<AiReviewResult> AnalyzeImageAsync(string imageUrl)
    {
        var tags = new List<string>();
        var productTypes = new[] { "电子产品", "书籍教材", "服装服饰", "生活用品", "运动器材", "美妆护肤", "食品饮料", "学习用品" };
        var conditions = new[] { "全新", "几乎全新", "轻微使用痕迹", "有磨损", "正常使用" };
        
        tags.Add(productTypes[_random.Next(productTypes.Length)]);
        tags.Add(conditions[_random.Next(conditions.Length)]);
        
        if (_random.NextDouble() > 0.1)
        {
            tags.Add("图片清晰");
        }
        else
        {
            tags.Add("图片模糊");
        }

        var result = new AiReviewResult
        {
            Approved = _random.NextDouble() > 0.05,
            Tags = tags,
            Message = "图片分析完成",
            GeneratedDescription = GenerateDescription(tags)
        };

        if (!result.Approved)
        {
            result.Issues.Add("图片内容不符合平台规定");
        }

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
            var imageResult = await AnalyzeImageAsync(url);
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