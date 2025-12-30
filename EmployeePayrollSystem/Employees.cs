using System;

namespace EmployeePayrollSystem
{
    public abstract class Employee : IEmployee
    {
        public string Name { get; set; }
        public string Position { get; set; }

        public Employee(string name, string position)
        {
            Name = name;
            Position = position;
        }

        public abstract decimal CalculateSalary();

        public virtual string GetInfo()
        {
            return $"{Name} ({Position})";
        }
    }

    public class HourlyEmployee : Employee
    {
        public decimal HourlyRate { get; set; }
        public int HoursWorked { get; set; }

        public HourlyEmployee(string name, decimal rate, int hours)
            : base(name, "Погодинний")
        {
            HourlyRate = rate;
            HoursWorked = hours;
        }

        public override decimal CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | {HoursWorked} год. * {HourlyRate} грн = {CalculateSalary()} грн";
        }
    }

    public class SalariedEmployee : Employee
    {
        public decimal MonthlySalary { get; set; }

        public SalariedEmployee(string name, decimal salary)
            : base(name, "Штатний")
        {
            MonthlySalary = salary;
        }

        public override decimal CalculateSalary()
        {
            return MonthlySalary;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Ставка: {CalculateSalary()} грн";
        }
    }

    public class SalesEmployee : Employee
    {
        public decimal BaseSalary { get; set; }
        public decimal SalesAmount { get; set; }
        public decimal CommissionRate { get; set; }

        public SalesEmployee(string name, decimal baseSalary, decimal sales, decimal rate)
            : base(name, "Менеджер з продажу")
        {
            BaseSalary = baseSalary;
            SalesAmount = sales;
            CommissionRate = rate;
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary + (SalesAmount * CommissionRate);
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $" | Ставка + {CommissionRate * 100}% від продажів = {CalculateSalary()} грн";
        }
    }
}