using BookApp.Domain.Entities.Common;

namespace BookApp.Domain.Entities;

public class ReadingProgress : BaseEntity
{
    public Guid UserId { get; set; }

    public Guid BookId { get; set; }

    public int CurrentChapter { get; set; }

    public double Percentage { get; set; }
}