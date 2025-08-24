namespace EF_Core_A03.Models;

internal class PartTimeEmployee : Employee
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }
    override public string ToString()
    {
        return $"Part Time Employee:\nId: {Id}, Name: {Name}, Email: {Email}, Address: {Address}, Hourly Rate: {HourlyRate}, Hours Worked: {HoursWorked}";
    }
}
