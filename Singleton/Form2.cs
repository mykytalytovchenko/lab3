using System;
using System.Globalization;
using System.Windows.Forms;
using SingletonLib;

namespace Singleton
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Employee emp = new Employee();
                emp.Name = txtName.Text;
                emp.Salary = ParseDecimal(txtSalary.Text);
                emp.Rate = ParseDecimal(txtRate.Text);
                emp.NormDays = int.Parse(txtNorm.Text);
                emp.WorkedDays = int.Parse(txtWorked.Text);

                Logger.GetInstance().Log("Користувач натиснув \"Розрахувати і додати\" для " + emp.Name);
                DbManager.GetInstance().AddEmployee(emp);
                RefreshList();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Log("Помилка введення даних: " + ex.Message);
                MessageBox.Show("Перевірте введені дані");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstEmployees.SelectedIndex < 0) return;
            Logger.GetInstance().Log("Користувач натиснув \"Видалити\"");
            DbManager.GetInstance().DeleteEmployee(lstEmployees.SelectedIndex);
            RefreshList();
        }

        private void RefreshList()
        {
            lstEmployees.Items.Clear();
            foreach (Employee emp in DbManager.GetInstance().GetEmployees())
            {
                lstEmployees.Items.Add(emp);
            }
        }

        private decimal ParseDecimal(string s)
        {
            return decimal.Parse(s.Replace(',', '.'), CultureInfo.InvariantCulture);
        }
    }
}
