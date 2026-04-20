using APITest.Models;

namespace APITest.Services;

public interface IDataService
{
    Task<List<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee> CreateAsync(Employee employee);
    Task<bool> UpdateAsync(int id, Employee employee);
    Task<bool> DeleteAsync(int id);
    Task<SampleDatabase> GetDatabaseAsync();
}
