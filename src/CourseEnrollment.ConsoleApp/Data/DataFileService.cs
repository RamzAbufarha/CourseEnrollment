using System.Text.Json;
using CourseEnrollment.Domain.Entities;

namespace CourseEnrollment.ConsoleApp.Data;

public class DataFileService
{
    private readonly string _filePath =
        Path.Combine(AppContext.BaseDirectory, "Data", "data.json");

    public async Task<AppData> LoadAsync()
    {
        Console.WriteLine($"Loading data from: {_filePath}");

        if (!File.Exists(_filePath))
        {
            return new AppData();
        }

        using FileStream stream = File.OpenRead(_filePath);

        AppData? data = await JsonSerializer.DeserializeAsync<AppData>(
            stream,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (data == null)
        {
            return new AppData();
        }

        Course? course = data.Courses.FirstOrDefault(
            c => c.Code == "COMP338"
        );

        Console.WriteLine($"Loaded COMP338 Capacity: {course?.Capacity}");

        return data;
    }

    public async Task SaveAsync(AppData data)
    {
        using FileStream stream = File.Create(_filePath);

        await JsonSerializer.SerializeAsync(
            stream,
            data,
            new JsonSerializerOptions { WriteIndented = true });
    }
}