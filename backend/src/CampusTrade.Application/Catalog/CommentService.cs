using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Catalog;

public class CommentService(ICommentRepository comments, IProductRepository products)
{
    public async Task<CommentDto> CreateAsync(int userId, int productId, string content, int? parentId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new AppException("留言内容不能为空");

        var product = await products.GetByIdWithDetailsAsync(productId, ct);
        if (product == null)
            throw new AppException("商品不存在", 404);

        var comment = new Comment
        {
            ProductId = productId,
            UserId = userId,
            ParentCommentId = parentId,
            Content = content.Trim(),
            CreatedAt = DateTime.UtcNow,
        };

        await comments.AddAsync(comment, ct);
        return new CommentDto
        {
            CommentId = comment.CommentId,
            ProductId = productId,
            UserId = userId,
            ParentCommentId = parentId,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
        };
    }

    public async Task<IReadOnlyList<CommentTreeDto>> GetByProductAsync(int productId, CancellationToken ct = default)
    {
        var commentList = await comments.GetByProductIdAsync(productId, ct);
        return commentList.Select(c => MapTree(c)).ToList();
    }

    private static CommentTreeDto MapTree(Comment c) => new()
    {
        CommentId = c.CommentId,
        UserId = c.UserId,
        Username = c.User?.Username ?? "",
        Content = c.Content,
        CreatedAt = c.CreatedAt,
        Replies = c.Replies.Select(r => MapReply(r)).ToList(),
    };

    private static ReplyDto MapReply(Comment r) => new()
    {
        CommentId = r.CommentId,
        UserId = r.UserId,
        Username = r.User?.Username ?? "",
        Content = r.Content,
        CreatedAt = r.CreatedAt,
    };
}

public class CommentDto
{
    public int CommentId { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CommentTreeDto
{
    public int CommentId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public IReadOnlyList<ReplyDto> Replies { get; set; } = Array.Empty<ReplyDto>();
}

public class ReplyDto
{
    public int CommentId { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class CreateCommentRequest
{
    public string Content { get; set; } = string.Empty;
    public int? ParentCommentId { get; set; }
}