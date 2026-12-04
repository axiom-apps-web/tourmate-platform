using Tourmate.Platform.FeedbackAndTourReviews.Domain.Model.ValueObjects;
using Tourmate.Platform.Shared.Domain.Model.Entities;

namespace Tourmate.Platform.FeedbackAndTourReviews.Domain.Model.Entities;


public class Comment : IAuditableEntity
{
    /// <summary>
    ///     Maximum number of characters allowed in the content of a comment.
    /// </summary>
    public const int MaxContentLength = 500;

    public Comment()
    {
        Content = string.Empty;
    }

    public Comment(string content) : this()
    {
        Content = content.Trim();
    }

    public CommentId Id { get; }
    public ReviewId ReviewId { get; private set; }
    public string Content { get; private set; }

    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    
    public void ChangeContent(string content)
    {
        Content = content.Trim();
    }

    /// <summary>
    ///     Checks whether a content exceeds the maximum length allowed for a comment.
    /// </summary>
    /// <param name="content">The content to check.</param>
    /// <returns>True when the content has more characters than <see cref="MaxContentLength" />; otherwise, false.</returns>
    public static bool IsTooLong(string? content) => content is not null && content.Trim().Length > MaxContentLength;
}