using System;
using System.Collections.Generic;
using System.Linq;

public class Movie
{
    public string Name { get; set; }
    public string Genre { get; set; }
    public int Duration { get; set; }

    public Movie(string name, string genre, int duration)
    {
        Name = name;
        Genre = genre;
        Duration = duration;
    }

    public static void DisplayMoviesByGenre(List<Movie> movies, string genre)
    {
        string genreLower = genre.ToLower();
        var filteredMovies = movies.Where(m => m.Genre.ToLower() == genreLower).ToList();

        if (filteredMovies.Count == 0)
        {
            Console.WriteLine($"Фильмы в жанре '{genre}' не найдены.");
            return;
        }

        Console.WriteLine($"\nФильмы в жанре '{genre}':");
        foreach (var movie in filteredMovies)
        {
            Console.WriteLine($"- {movie.Name} ({movie.Duration} мин.)");
        }
    }

    public static int GetTotalDuration(List<Movie> movies)
    {
        return movies.Sum(m => m.Duration);
    }

    public static string NormalizeGenre(string genre)
    {
        if (string.IsNullOrEmpty(genre))
            return genre;

        string genreLower = genre.ToLower();
        return char.ToUpper(genreLower[0]) + genreLower.Substring(1);
    }
}

class Program
{
    static void Main()
    {
        List<Movie> movies = new List<Movie>
        {
            new Movie("Побег из Шоушенка", "драма", 142),
            new Movie("Крёстный отец", "драма", 175),
            new Movie("Тёмный рыцарь", "боевик", 152),
            new Movie("Криминальное чтиво", "криминал", 154),
            new Movie("Властелин колец: Братство кольца", "фэнтези", 178),
            new Movie("Матрица", "фантастика", 136),
            new Movie("Бойцовский клуб", "драма", 139)
        };

        Console.WriteLine("=== ВСЕ ФИЛЬМЫ ===");
        foreach (var movie in movies)
        {
            Console.WriteLine($"{movie.Name} | {movie.Genre} | {movie.Duration} мин.");
        }

        Console.WriteLine("\n=== ПОИСК ПО ЖАНРУ ===");
        Movie.DisplayMoviesByGenre(movies, "ДРАМА");
        Movie.DisplayMoviesByGenre(movies, "комедия");

        int totalDuration = Movie.GetTotalDuration(movies);
        Console.WriteLine($"\n=== ОБЩАЯ ДЛИТЕЛЬНОСТЬ ===");
        Console.WriteLine($"Общая длительность всех фильмов: {totalDuration} мин.");
        Console.WriteLine($"Это {totalDuration / 60} ч. {totalDuration % 60} мин.");

        Console.WriteLine("\n=== НОРМАЛИЗАЦИЯ ЖАНРА ===");
        string genre1 = "фэнтези";
        string genre2 = "БОЕВИК";
        string genre3 = "дРаМа";

        Console.WriteLine($"Исходный жанр: '{genre1}' -> нормализованный: '{Movie.NormalizeGenre(genre1)}'");
        Console.WriteLine($"Исходный жанр: '{genre2}' -> нормализованный: '{Movie.NormalizeGenre(genre2)}'");
        Console.WriteLine($"Исходный жанр: '{genre3}' -> нормализованный: '{Movie.NormalizeGenre(genre3)}'");
    }
}