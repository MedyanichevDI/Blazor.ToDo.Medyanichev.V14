using Blazor.ToDo.Medyanichev.V14.Models;
using System.Text.Json;

namespace Blazor.ToDo.Medyanichev.V14.Services;

public sealed class TourCatalog
{
    private readonly string _reviewsFile;
    private readonly object _reviewsLock = new();

    public TourCatalog(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataDirectory);
        _reviewsFile = Path.Combine(dataDirectory, "reviews.json");
        LoadReviews();
    }

    public IReadOnlyList<Place> Places { get; } =
    [
        new() { Id = 1, Name = "Набережная Туры", Category = "Природа", Address = "ул. Республики, 1", Description = "Четыре уровня прогулочной набережной, мост Влюблённых и виды на реку.", X = 18, Y = 68 },
        new() { Id = 2, Name = "Мост Влюблённых", Category = "Архитектура", Address = "ул. Республики", Description = "Знаковый пешеходный мост и одна из лучших панорам исторического центра.", X = 35, Y = 56 },
        new() { Id = 3, Name = "Цветной бульвар", Category = "Отдых", Address = "ул. Герцена, 63", Description = "Городской парк, площадь цирка и колесо обозрения в самом центре.", X = 51, Y = 43 },
        new() { Id = 4, Name = "Музей «Городская Дума»", Category = "История", Address = "ул. Ленина, 2", Description = "Историческое здание музея с коллекцией о природе и прошлом Тюменского края.", X = 67, Y = 32 },
        new() { Id = 5, Name = "Сквер Сибирских кошек", Category = "История", Address = "ул. Первомайская", Description = "Небольшой сквер с необычными скульптурами и историей военного времени.", X = 81, Y = 49 }
    ];

    public IReadOnlyList<Guide> Guides { get; } =
    [
        new() { Id = 1, Name = "Анна Соколова", Specialty = "История старого города", Bio = "Проводит прогулки по историческому центру и набережной." },
        new() { Id = 2, Name = "Михаил Кузнецов", Specialty = "Городские легенды", Bio = "Рассказывает о людях, архитектуре и малоизвестных местах Тюмени." }
    ];

    public List<Tour> Tours { get; } =
    [
        new() { Id = 1, Title = "Сердце старой Тюмени", Description = "Прогулка от набережной через мост к историческим улицам и музею.", Duration = "2 ч 30 мин", Difficulty = "Лёгкий", GuideId = 1, PlaceIds = [1, 2, 4] },
        new() { Id = 2, Title = "Зелёные островки центра", Description = "Парки, скверы и любимые места горожан в центре Тюмени.", Duration = "1 ч 45 мин", Difficulty = "Лёгкий", GuideId = 2, PlaceIds = [3, 5, 1] }
    ];

    public void AddReview(int tourId, string author, string text, int rating)
    {
        lock (_reviewsLock)
        {
            var tour = Tours.FirstOrDefault(t => t.Id == tourId);
            if (tour is null || string.IsNullOrWhiteSpace(author) || string.IsNullOrWhiteSpace(text) || rating is < 1 or > 5) return;
            tour.Reviews.Add(new TourReview { Author = author.Trim(), Text = text.Trim(), Rating = rating });
            SaveReviews();
        }
    }

    private void LoadReviews()
    {
        if (!File.Exists(_reviewsFile)) return;

        try
        {
            var storedReviews = JsonSerializer.Deserialize<Dictionary<int, List<TourReview>>>(File.ReadAllText(_reviewsFile));
            if (storedReviews is null) return;

            foreach (var (tourId, reviews) in storedReviews)
            {
                var tour = Tours.FirstOrDefault(item => item.Id == tourId);
                if (tour is not null) tour.Reviews.AddRange(reviews);
            }
        }
        catch (JsonException)
        {
            // Повреждённый файл не должен мешать запуску приложения.
        }
    }

    private void SaveReviews()
    {
        var storedReviews = Tours.ToDictionary(tour => tour.Id, tour => tour.Reviews);
        var json = JsonSerializer.Serialize(storedReviews, new JsonSerializerOptions { WriteIndented = true });
        var temporaryFile = _reviewsFile + ".tmp";
        File.WriteAllText(temporaryFile, json);
        File.Move(temporaryFile, _reviewsFile, overwrite: true);
    }
}
