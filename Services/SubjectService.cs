using System.IO;
using System.Text.Json;
using Study_planner.Models;

namespace Study_planner.Services
{
    public class SubjectService
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _options = new() { WriteIndented = true };
        private List<Subject> _subjects = new();

        public SubjectService()
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "StudyPlanner");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, "subjects.json");
        }

        public async Task<IReadOnlyList<Subject>> GetAllAsync()
        {
            if (_subjects.Count == 0 && File.Exists(_filePath))
            {
                await using var stream = File.OpenRead(_filePath);
                _subjects = await JsonSerializer.DeserializeAsync<List<Subject>>(stream, _options)
                            ?? new List<Subject>();
            }
            return _subjects;
        }

        public async Task AddAsync(Subject subject)
        {
            await GetAllAsync();
            _subjects.Add(subject);
            await SaveAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            await GetAllAsync();
            _subjects.RemoveAll(s => s.Id == id);
            await SaveAsync();
        }

        private async Task SaveAsync()
        {
            await using var stream = File.Create(_filePath);
            await JsonSerializer.SerializeAsync(stream, _subjects, _options);
        }
    }
}
