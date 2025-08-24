namespace EF_Core_A03.Models;

internal class FullTimeEmployee : Employee
{
    public decimal MonthlySalary { get; set; }

    override public string ToString()
    {
        return $"Full Time Employee:\nId: {Id}, Name: {Name}, Email: {Email}, Address: {Address}, Monthly Salary: {MonthlySalary}";
    }
}
