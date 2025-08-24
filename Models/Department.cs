namespace EF_Core_A03.Models;

internal class Department
{ 
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Employee> Employees { get; set; } = [];
}
