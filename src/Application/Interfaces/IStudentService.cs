using Domain.Entities;

namespace Application.Interfaces;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(string id);
    Task AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(string id);
}
