using System.Text.Json.Serialization;

namespace APITest.Models;

public class SampleDatabase
{
    [JsonPropertyName("lastId")]
    public int LastId { get; set; }

    [JsonPropertyName("people")]
    public List<Employee> Employees { get; set; } = new();
}
