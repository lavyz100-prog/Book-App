using BookApp.Domain.Entities.Common;

namespace BookApp.Domain.Entities;

public class Bookmark : BaseEntity
{
    public Guid UserId { get; set; }

    public Guid BookId { get; set; }

    public int ChapterIndex { get; set; }

    public string Position { get; set; } = string.Empty;
}