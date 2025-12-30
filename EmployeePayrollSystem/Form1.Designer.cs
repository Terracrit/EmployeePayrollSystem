namespace EmployeePayrollSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtParam1 = new System.Windows.Forms.TextBox();
            this.lblParam1 = new System.Windows.Forms.Label();
            this.txtParam2 = new System.Windows.Forms.TextBox();
            this.lblParam2 = new System.Windows.Forms.Label();
            this.txtParam3 = new System.Windows.Forms.TextBox();
            this.lblParam3 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lstEmployees = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblMaxSalary = new System.Windows.Forms.Label();
            this.lblTotalPayroll = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();

            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(12, 29);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(200, 21);
            this.cmbType.TabIndex = 0;
            this.cmbType.SelectedIndexChanged += new System.EventHandler(this.cmbType_SelectedIndexChanged);

            this.txtName.Location = new System.Drawing.Point(12, 75);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 20);
            this.txtName.TabIndex = 1;

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Тип працівника:";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ім'я:";

            this.txtParam1.Location = new System.Drawing.Point(12, 123);
            this.txtParam1.Name = "txtParam1";
            this.txtParam1.Size = new System.Drawing.Size(200, 20);
            this.txtParam1.TabIndex = 4;

            this.lblParam1.AutoSize = true;
            this.lblParam1.Location = new System.Drawing.Point(12, 107);
            this.lblParam1.Name = "lblParam1";
            this.lblParam1.Size = new System.Drawing.Size(61, 13);
            this.lblParam1.TabIndex = 5;
            this.lblParam1.Text = "Параметр:";

            this.txtParam2.Location = new System.Drawing.Point(12, 171);
            this.txtParam2.Name = "txtParam2";
            this.txtParam2.Size = new System.Drawing.Size(200, 20);
            this.txtParam2.TabIndex = 6;

            this.lblParam2.AutoSize = true;
            this.lblParam2.Location = new System.Drawing.Point(12, 155);
            this.lblParam2.Name = "lblParam2";
            this.lblParam2.Size = new System.Drawing.Size(61, 13);
            this.lblParam2.TabIndex = 7;
            this.lblParam2.Text = "Параметр:";

            this.txtParam3.Location = new System.Drawing.Point(12, 219);
            this.txtParam3.Name = "txtParam3";
            this.txtParam3.Size = new System.Drawing.Size(200, 20);
            this.txtParam3.TabIndex = 8;

            this.lblParam3.AutoSize = true;
            this.lblParam3.Location = new System.Drawing.Point(12, 203);
            this.lblParam3.Name = "lblParam3";
            this.lblParam3.Size = new System.Drawing.Size(61, 13);
            this.lblParam3.TabIndex = 9;
            this.lblParam3.Text = "Параметр:";

            this.btnAdd.BackColor = System.Drawing.Color.PaleGreen;
            this.btnAdd.Location = new System.Drawing.Point(12, 255);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(200, 35);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Додати працівника";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnRemove.BackColor = System.Drawing.Color.LightCoral;
            this.btnRemove.Location = new System.Drawing.Point(232, 255);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(150, 35);
            this.btnRemove.TabIndex = 11;
            this.btnRemove.Text = "Видалити обраного";
            this.btnRemove.UseVisualStyleBackColor = false;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);

            this.lstEmployees.HorizontalScrollbar = true;
            this.lstEmployees.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstEmployees.FormattingEnabled = true;
            this.lstEmployees.Location = new System.Drawing.Point(232, 29);
            this.lstEmployees.Name = "lstEmployees";
            this.lstEmployees.Size = new System.Drawing.Size(340, 212);
            this.lstEmployees.TabIndex = 12;

            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.lblMaxSalary);
            this.groupBox1.Controls.Add(this.lblTotalPayroll);
            this.groupBox1.Controls.Add(this.btnCalculate);
            this.groupBox1.Location = new System.Drawing.Point(12, 310);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(560, 100);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Статистика та Аналітика";

            this.lblMaxSalary.AutoSize = true;
            this.lblMaxSalary.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMaxSalary.Location = new System.Drawing.Point(15, 65);
            this.lblMaxSalary.Name = "lblMaxSalary";
            this.lblMaxSalary.Size = new System.Drawing.Size(111, 15);
            this.lblMaxSalary.TabIndex = 2;
            this.lblMaxSalary.Text = "Топ працівник: -";

            this.lblTotalPayroll.AutoSize = true;
            this.lblTotalPayroll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalPayroll.Location = new System.Drawing.Point(15, 30);
            this.lblTotalPayroll.Name = "lblTotalPayroll";
            this.lblTotalPayroll.Size = new System.Drawing.Size(96, 15);
            this.lblTotalPayroll.TabIndex = 1;
            this.lblTotalPayroll.Text = "Фонд ЗП: -";

            this.btnCalculate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCalculate.Location = new System.Drawing.Point(400, 30);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(140, 50);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Оновити статистику";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.MinimumSize = new System.Drawing.Size(600, 450);
            this.ClientSize = new System.Drawing.Size(600, 430);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lstEmployees);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblParam3);
            this.Controls.Add(this.txtParam3);
            this.Controls.Add(this.lblParam2);
            this.Controls.Add(this.txtParam2);
            this.Controls.Add(this.lblParam1);
            this.Controls.Add(this.txtParam1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.cmbType);
            this.Name = "Form1";
            this.Text = "Lab4 - Система обліку працівників";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtParam1;
        private System.Windows.Forms.Label lblParam1;
        private System.Windows.Forms.TextBox txtParam2;
        private System.Windows.Forms.Label lblParam2;
        private System.Windows.Forms.TextBox txtParam3;
        private System.Windows.Forms.Label lblParam3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.ListBox lstEmployees;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblMaxSalary;
        private System.Windows.Forms.Label lblTotalPayroll;
        private System.Windows.Forms.Button btnCalculate;
    }
}