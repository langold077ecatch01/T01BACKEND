// src/T01Api.Domain/Entities/T01.cs
namespace T01Api.Domain.Entities;

public class T01
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 可以放純業務邏輯
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Name cannot be empty.");
    }
}
