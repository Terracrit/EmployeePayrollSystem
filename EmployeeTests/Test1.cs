using Microsoft.VisualStudio.TestTools.UnitTesting;
using EmployeePayrollSystem;
using System;

namespace EmployeeTests
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void HourlyEmployee_CalculateSalary_ReturnsCorrectValue()
        {
            var emp = new HourlyEmployee("Ivan", 100, 10);
            decimal expected = 1000;

            decimal actual = emp.CalculateSalary();

            Assert.AreEqual(expected, actual, "Зарплата погодинника розрахована неправильно.");
        }

        [TestMethod]
        public void SalariedEmployee_CalculateSalary_ReturnsMonthlySalary()
        {
            var emp = new SalariedEmployee("Petro", 5000);
            decimal expected = 5000;

            decimal actual = emp.CalculateSalary();

            Assert.AreEqual(expected, actual, "Зарплата штатного працівника має дорівнювати окладу.");
        }

        [TestMethod]
        public void SalesEmployee_CalculateSalary_ReturnsBasePlusCommission()
        {
            var emp = new SalesEmployee("Oleg", 2000, 10000, 0.05m);
            decimal expected = 2500;

            decimal actual = emp.CalculateSalary();

            Assert.AreEqual(expected, actual, "Зарплата менеджера розрахована неправильно.");
        }

        [TestMethod]
        public void HourlyEmployee_ZeroHours_ReturnsZero()
        {
            var emp = new HourlyEmployee("Lazy Guy", 500, 0);
            decimal expected = 0;

            decimal actual = emp.CalculateSalary();

            Assert.AreEqual(expected, actual, "Якщо годин 0, зарплата має бути 0.");
        }

        [TestMethod]
        public void SalesEmployee_NoSales_ReturnsOnlyBaseSalary()
        {
            var emp = new SalesEmployee("Sad Manager", 3000, 0, 0.1m);
            decimal expected = 3000;

            decimal actual = emp.CalculateSalary();

            Assert.AreEqual(expected, actual, "Без продажів менеджер має отримати тільки голу ставку.");
        }

        [TestMethod]
        public void SalariedEmployee_GetInfo_ContainsNameAndPosition()
        {
            var emp = new SalariedEmployee("Maria", 15000);

            string info = emp.GetInfo();

            StringAssert.Contains(info, "Maria");
            StringAssert.Contains(info, "Штатний");
        }

        [TestMethod]
        public void HourlyEmployee_Constructor_SetsPropertiesCorrectly()
        {
            string name = "Tester";
            decimal rate = 55.5m;
            int hours = 8;
            var emp = new HourlyEmployee(name, rate, hours);

            Assert.AreEqual(name, emp.Name);
            Assert.AreEqual(rate, emp.HourlyRate);
            Assert.AreEqual(hours, emp.HoursWorked);
        }

        [TestMethod]
        public void HourlyEmployee_IsInstanceOf_Employee()
        {
            var emp = new HourlyEmployee("Test", 100, 10);

            Assert.IsInstanceOfType(emp, typeof(Employee));
        }

        [TestMethod]
        public void SalariedEmployee_Implements_IEmployeeInterface()
        {
            var emp = new SalariedEmployee("Test", 1000);

            Assert.IsNotNull(emp as IEmployee, "Клас має реалізовувати інтерфейс IEmployee.");
        }

        [TestMethod]
        public void SalesEmployee_LargeNumbers_CalculatesCorrectly()
        {
            var emp = new SalesEmployee("CEO", 1000000, 10000000, 0.1m);
            decimal expected = 2000000;

            decimal actual = emp.CalculateSalary();

            Assert.AreEqual(expected, actual);
        }
    }
}