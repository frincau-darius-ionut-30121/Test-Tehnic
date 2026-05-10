using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services
{
    
    public class GradeService : IGradeService
    {
        private readonly IGradeRepository _repository;

      
        public GradeService(IGradeRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Grade>> GetFilteredGradesAsync(int n)
        {
            
            var allGrades = await _repository.GetAllAsync();

           
            return allGrades
                .Where(g => g.IsActive && g.Value >= 5)
                .Take(n)
                .ToList();
        }

        public async Task<Grade?> GetGradeByIdAsync(int id)
        {
            
            return await _repository.GetByIdAsync(id);
        }
    }
}