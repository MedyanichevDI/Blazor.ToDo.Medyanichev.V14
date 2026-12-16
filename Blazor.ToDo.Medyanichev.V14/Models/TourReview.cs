namespace Blazor.ToDo.Medyanichev.V14.Models;

public sealed class TourReview
{
    public required string Author { get; init; }
    public required string Text { get; init; }
    public int Rating { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.Now;
}
