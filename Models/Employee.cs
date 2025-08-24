namespace EF_Core_A03.Models;

internal class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    // Navigation Property
    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
}
