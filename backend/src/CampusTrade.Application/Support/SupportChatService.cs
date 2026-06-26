namespace CampusTrade.Application.Support;

/// <summary>本地 FAQ 智能匹配客服（免费，不调用外部 API）</summary>
public class SupportChatService
{
    public SupportChatResponse Chat(string? message)
    {
        var text = (message ?? "").Trim();
        if (string.IsNullOrEmpty(text))
        {
            return new SupportChatResponse
            {
                Reply = """
                    你好！我是校园二手智能客服 🤝
                    我已内置常见问答，可直接输入问题，或点击下方快捷提问。
                    涵盖：下单、取消、确认完成、信用分、评价、求购、申诉、发布商品等。
                    """,
                Suggestions = SupportFaqData.DefaultSuggestions,
                Source = "faq",
            };
        }

        var match = MatchFaq(text);
        if (match != null)
        {
            return new SupportChatResponse
            {
                Reply = match.Answer,
                Suggestions = match.RelatedQuestions.Length > 0
                    ? match.RelatedQuestions
                    : SupportFaqData.DefaultSuggestions,
                Source = "faq",
                MatchedQuestion = match.Question,
                Category = match.Category,
            };
        }

        return new SupportChatResponse
        {
            Reply = """
                暂未匹配到您的问题，您可以换个说法试试，例如：
                • 「如何下单」  • 「怎么取消订单」  • 「信用分规则」
                • 「求购怎么用」  • 「如何申诉」

                若仍无法解决，请前往「反馈申诉」提交工单，管理员会人工处理。
                """,
            Suggestions = SupportFaqData.DefaultSuggestions,
            Source = "faq",
        };
    }

    public IReadOnlyList<FaqCategoryDto> GetFaqCatalog()
    {
        return SupportFaqData.All
            .GroupBy(f => f.Category)
            .Select(g => new FaqCategoryDto
            {
                Category = g.Key,
                Items = g.Select(f => new FaqItemDto
                {
                    Question = f.Question,
                    Answer = f.Answer,
                }).ToList(),
            })
            .ToList();
    }

    private static FaqEntry? MatchFaq(string input)
    {
        var normalized = Normalize(input);
        FaqEntry? best = null;
        var bestScore = 0;

        foreach (var entry in SupportFaqData.All)
        {
            var score = ScoreEntry(normalized, entry);
            if (score > bestScore)
            {
                bestScore = score;
                best = entry;
            }
        }

        return bestScore >= 6 ? best : null;
    }

    private static int ScoreEntry(string normalized, FaqEntry entry)
    {
        var score = 0;

        var questionNorm = Normalize(entry.Question);
        if (normalized == questionNorm)
            return 100;
        if (normalized.Contains(questionNorm) || questionNorm.Contains(normalized))
            score += 40;

        foreach (var kw in entry.Keywords)
        {
            var k = Normalize(kw);
            if (string.IsNullOrEmpty(k))
                continue;
            if (normalized.Contains(k))
                score += k.Length >= 4 ? 12 : 8;
        }

        // 按问句里的实词再补分
        foreach (var token in normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token.Length < 2)
                continue;
            if (questionNorm.Contains(token))
                score += 5;
        }

        return score;
    }

    private static string Normalize(string text) =>
        text.Trim().ToLowerInvariant()
            .Replace('？', '?')
            .Replace('！', '!')
            .Replace('，', ' ')
            .Replace('。', ' ')
            .Replace('?', ' ')
            .Replace('!', ' ');
}
