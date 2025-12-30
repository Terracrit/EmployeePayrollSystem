using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace EmployeePayrollSystem
{
    public partial class Form1 : Form
    {
        private List<Employee> staff = new List<Employee>();

        public Form1()
        {
            InitializeComponent();
            cmbType.Items.Add("Погодинний");
            cmbType.Items.Add("Штатний");
            cmbType.Items.Add("Менеджер з продажу");
            cmbType.SelectedIndex = 0;

            UpdateInputVisibility();
        }

        private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateInputVisibility();
        }

        private void UpdateInputVisibility()
        {
            txtParam3.Visible = lblParam3.Visible = false;

            switch (cmbType.SelectedIndex)
            {
                case 0:
                    lblParam1.Text = "Погодинна ставка (грн):";
                    lblParam2.Text = "Відпрацьовано годин:";
                    lblParam2.Visible = txtParam2.Visible = true;
                    break;
                case 1:
                    lblParam1.Text = "Місячний оклад (грн):";
                    lblParam2.Visible = txtParam2.Visible = false;
                    break;
                case 2:
                    lblParam1.Text = "Базова ставка (грн):";
                    lblParam2.Text = "Сума продажів (грн):";
                    lblParam3.Text = "Комісія (0.01 - 1.0):";
                    lblParam2.Visible = txtParam2.Visible = true;
                    lblParam3.Visible = txtParam3.Visible = true;
                    break;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                if (string.IsNullOrWhiteSpace(name)) throw new Exception("Введіть ім'я!");

                Employee newEmployee = null;


                string cleanP1 = txtParam1.Text.Replace(',', '.');
                decimal p1 = decimal.Parse(cleanP1, System.Globalization.CultureInfo.InvariantCulture);

                switch (cmbType.SelectedIndex)
                {
                    case 0:
                        int hours = int.Parse(txtParam2.Text);
                        newEmployee = new HourlyEmployee(name, p1, hours);
                        break;

                    case 1:
                        newEmployee = new SalariedEmployee(name, p1);
                        break;

                    case 2:
                        string cleanSales = txtParam2.Text.Replace(',', '.');
                        decimal sales = decimal.Parse(cleanSales, System.Globalization.CultureInfo.InvariantCulture);

                        string cleanComm = txtParam3.Text.Replace(',', '.');
                        decimal comm = decimal.Parse(cleanComm, System.Globalization.CultureInfo.InvariantCulture);

                        newEmployee = new SalesEmployee(name, p1, sales, comm);
                        break;
                }

                staff.Add(newEmployee);
                UpdateList();
                ClearInputs();
            }
            catch (FormatException)
            {
                MessageBox.Show("Перевірте правильність числових полів! (Можна використовувати і крапку, і кому)", "Помилка формату", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstEmployees.SelectedIndex != -1)
            {
                staff.RemoveAt(lstEmployees.SelectedIndex);
                UpdateList();
            }
        }

        private void UpdateList()
        {
            lstEmployees.Items.Clear();
            foreach (var emp in staff)
            {
                lstEmployees.Items.Add(emp.GetInfo());
            }
            CalculateStatistics();
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtParam1.Clear();
            txtParam2.Clear();
            txtParam3.Clear();
        }

        private void CalculateStatistics()
        {
            if (staff.Count == 0)
            {
                lblTotalPayroll.Text = "Фонд ЗП: 0 грн";
                lblMaxSalary.Text = "Топ працівник: -";
                return;
            }

            decimal totalSalary = staff.Sum(emp => emp.CalculateSalary());

            decimal taxes = totalSalary * 0.195m;

            var richEmployee = staff.OrderByDescending(emp => emp.CalculateSalary()).First();

            lblTotalPayroll.Text = $"Фонд: {totalSalary} грн (Податки: {taxes:F2})";
            lblMaxSalary.Text = $"Лідер: {richEmployee.Name} ({richEmployee.CalculateSalary()} грн)";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Статистику оновлено автоматично!", "Інфо");
        }
    }
}