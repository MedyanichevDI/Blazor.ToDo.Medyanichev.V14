namespace Blazor.ToDo.Medyanichev.V14.Models;

public sealed class Place
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required string Description { get; init; }
    public required string Address { get; init; }
    public double X { get; init; }
    public double Y { get; init; }
}
