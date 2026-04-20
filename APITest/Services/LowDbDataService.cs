using D20Tek.LowDb;
using APITest.Models;

namespace APITest.Services;

public class LowDbDataService : IDataService
{
    private readonly object _db;

    public LowDbDataService(object db)
    {
        _db = db;
    }

    private SampleDatabase? GetData()
    {
        try
        {
            var method = _db.GetType().GetMethod("Get");
            return method?.Invoke(_db, null) as SampleDatabase;
        }
        catch
        {
            return null;
        }
    }

    private async Task UpdateDatabase()
    {
        try
        {
            var method = _db.GetType().GetMethod("UpdateAsync");
            if (method != null)
            {
                var updateFunc = new Func<SampleDatabase, SampleDatabase>(db => db);
                var task = method.Invoke(_db, new object[] { updateFunc });
                if (task is System.Threading.Tasks.Task t)
                {
                    await t;
                }
            }
        }
        catch { }
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        var data = GetData();
        return await Task.FromResult(data?.Employees ?? new List<Employee>());
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        var data = GetData();
        return await Task.FromResult(data?.Employees.FirstOrDefault(e => e.Id == id));
    }

    public async Task<Employee> CreateAsync(Employee employee)
    {
        var data = GetData();
        if (data != null)
        {
            data.LastId++;
            employee.Id = data.LastId;
            data.Employees.Add(employee);
            await UpdateDatabase();
        }
        return employee;
    }
    public async Task<bool> UpdateAsync(int id, Employee employee)
    {
        var data = GetData();
        if (data == null)
            return false;

        var existing = data.Employees.FirstOrDefault(e => e.Id == id);
        if (existing == null)
            return false;

        existing.Name = string.IsNullOrWhiteSpace(employee.Name) ? existing.Name : employee.Name;
        existing.Email = string.IsNullOrWhiteSpace(employee.Email) ? existing.Email : employee.Email;
        existing.Hours = employee.Hours > 0 ? employee.Hours : existing.Hours;
        existing.Rate = employee.Rate > 0 ? employee.Rate : existing.Rate;
        
        await UpdateDatabase();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var data = GetData();
        if (data == null)
            return false;

        var employee = data.Employees.FirstOrDefault(e => e.Id == id);
        if (employee == null)
            return false;

        data.Employees.Remove(employee);
        await UpdateDatabase();
        return true;
    }

    public async Task<SampleDatabase> GetDatabaseAsync()
    {
        var data = GetData();
        return await Task.FromResult(data ?? new SampleDatabase());
    }
}
