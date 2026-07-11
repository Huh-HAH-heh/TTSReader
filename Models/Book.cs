
using SQLite;

namespace BookReader.Models;

using Microsoft.Maui.Controls;
public class Book
{
    [PrimaryKey]
    public Guid Id { get; set; }
    [Indexed]
    public string Title { get; set; } = string.Empty;
  
    public BookStatus Status {  get; set; }= BookStatus.Visible;
    public string Author { get; set; } = string.Empty;

    [Unique]
    public string FilePath { get; set; } = string.Empty;
    public string? CoverPath { get; set; }
    public DateTime AddedAt { get; set; }

    public DateTime? LastOpenedAt { get; set; }
    public int LastChapterIndex { get; set; } = 0;

    public int LastParagraphIndex { get; set; } = 0;

    public bool TtsEnabled { get; set; } = false;

}
public enum BookStatus
{
    Visible = 0,
    Hidden = 1,
    Broken = 2,
    Missing = 3
}


