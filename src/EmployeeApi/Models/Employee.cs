namespace EmployeeApi.Models;

public record Employee(int Id, string Name, string Department, string Email = "")
{
    public int Id { get; init; } = Id;
    public string Name { get; init; } = Name;
    public string Department { get; init; } = Department;
    public string Email { get; init; } = Email;

    public override string ToString() => $"{Id}: {Name} ({Department}) - {Email}";
}
