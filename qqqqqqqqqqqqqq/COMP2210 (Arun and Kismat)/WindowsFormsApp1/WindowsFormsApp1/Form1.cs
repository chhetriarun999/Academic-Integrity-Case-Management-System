using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {


       
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String username = textBox1.Text;
            String password = textBox2.Text;

            // STUDENT LOGIN
            if (username.StartsWith("stu") && password == "student")
            {
                Info newform = new Info("student"); 
                newform.FormClosed += (s, args) => this.Show();
                newform.Show();
                this.Hide();
            }
            // DEPARTMENT CHAIR / DEAN LOGIN
            else if (username == "department" && password == "department")
            {
                Info newform = new Info("department");
                newform.FormClosed += (s, args) => this.Show();
                newform.Show();
                this.Hide();
            }
            // FACULTY MEMBER LOGIN
            else if (username == "faculty" && password == "faculty")
            {
                Info newform = new Info("faculty");
                newform.FormClosed += (s, args) => this.Show();
                newform.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Login");
            }
        }



    }
}
