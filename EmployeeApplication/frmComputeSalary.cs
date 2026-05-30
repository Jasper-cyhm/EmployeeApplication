using EmployeeApplication;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class frmComputeSalary : Form
    {
        public frmComputeSalary()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                PartTimeEmployee employee = new PartTimeEmployee(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
                int hoursWorked = int.Parse(textBox6.Text);
                double ratePerHour = double.Parse(textBox5.Text);

                textBox7.Text = employee.FirstName;
                textBox8.Text = employee.LastName;
                employee.ComputeSalary(hoursWorked, ratePerHour);
                textBox9.Text = employee.GetSalary().ToString("N2");
            }
            catch
            {
                MessageBox.Show("Invalid Output! check your numeric entries");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox9.Clear();
            textBox1.Focus();
             
        }
    }

}