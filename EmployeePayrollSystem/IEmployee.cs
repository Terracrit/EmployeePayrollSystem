namespace EmployeePayrollSystem
{
    public interface IEmployee
    {
        string Name { get; set; }
        string Position { get; set; }

        decimal CalculateSalary();
        string GetInfo();
    }
}