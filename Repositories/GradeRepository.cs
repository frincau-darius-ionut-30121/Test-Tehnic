using System.Net.Http.Json;
using System.Text.Json;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models; 
namespace Siemens.Internship2026.GradeBook.Repositories;


public class GradeRepository : IGradeRepository
{
    private readonly HttpClient _httpClient;

    
    private const string GITUrl = "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/145b121103dd1...";

    public GradeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    
    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        var response = await _httpClient.GetAsync(GITUrl);
        response.EnsureSuccessStatusCode();

        var grades = await response.Content.ReadFromJsonAsync<IEnumerable<Grade>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return grades ?? Enumerable.Empty<Grade>();
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        var grades = await GetAllAsync();
        return grades.FirstOrDefault(i => i.Id == id);
    }
}