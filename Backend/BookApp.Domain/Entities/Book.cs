using BookApp.Domain.Entities.Common;

namespace BookApp.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public string Genre { get; set; } = string.Empty;

    public string Language { get; set; } = string.Empty;

    public DateTime? PublishedDate { get; set; }

    public string CoverImagePath { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public int ChapterCount { get; set; }

    public int PageCount { get; set; }
}