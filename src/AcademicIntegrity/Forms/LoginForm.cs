using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AcademicIntegrity
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Text = "Academic Integrity — Demo Login";
            textBox1.Clear();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


       
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String username = textBox1.Text.Trim();
            String password = textBox2.Text;

            // STUDENT LOGIN
            if (username.StartsWith("stu", StringComparison.OrdinalIgnoreCase) && password == "student")
            {
                DashboardForm newform = new DashboardForm("student"); 
                newform.FormClosed += (s, args) => this.Show();
                newform.Show();
                textBox2.Clear();
                this.Hide();
            }
            // DEPARTMENT CHAIR / DEAN LOGIN
            else if (username == "department" && password == "department")
            {
                DashboardForm newform = new DashboardForm("department");
                newform.FormClosed += (s, args) => this.Show();
                newform.Show();
                textBox2.Clear();
                this.Hide();
            }
            // FACULTY MEMBER LOGIN
            else if (username == "faculty" && password == "faculty")
            {
                DashboardForm newform = new DashboardForm("faculty");
                newform.FormClosed += (s, args) => this.Show();
                newform.Show();
                textBox2.Clear();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Login");
            }
        }



    }
}
