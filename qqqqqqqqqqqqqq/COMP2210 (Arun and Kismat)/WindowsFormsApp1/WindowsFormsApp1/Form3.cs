using System;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            form3_data();

            // 🔒 Lock controls if not faculty
            if (Info.userRole != "faculty"  )
            {
                LockControls2();
            }
            if (Info.userRole != "student")
            {
                LockControls1();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (StreamWriter write = new StreamWriter(Info.currentFilePath, true))
            {
                write.WriteLine("=== FORM3 DATA ===");
                write.WriteLine("Masked ID: " + maskedTextBox1.Text);
                write.WriteLine("Check 1: " + checkBox1.Checked);
                write.WriteLine("Check 2: " + checkBox2.Checked);
                write.WriteLine("TextBox1: " + textBox1.Text);
                write.WriteLine("TextBox2: " + textBox2.Text);
                write.WriteLine("Date1: " + dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                write.WriteLine("Date2: " + dateTimePicker2.Value.ToString("yyyy-MM-dd"));
                write.WriteLine("TextBox3: " + textBox3.Text);
                write.WriteLine("TextBox4: " + textBox4.Text);
                write.WriteLine();
            }

            MessageBox.Show("Form3 data saved successfully!");
        }

        private void form3_data()
        {
            if (!string.IsNullOrEmpty(Info.currentFilePath) && File.Exists(Info.currentFilePath))
            {
                string[] lines = File.ReadAllLines(Info.currentFilePath);
                foreach (string line in lines)
                {
                    if (line.StartsWith("Masked ID: "))
                        maskedTextBox1.Text = line.Substring(11);
                    else if (line.StartsWith("Check 1: "))
                        checkBox1.Checked = bool.Parse(line.Substring(9));
                    else if (line.StartsWith("Check 2: "))
                        checkBox2.Checked = bool.Parse(line.Substring(9));
                    else if (line.StartsWith("TextBox1: "))
                        textBox1.Text = line.Substring(10);
                    else if (line.StartsWith("TextBox2: "))
                        textBox2.Text = line.Substring(10);
                    else if (line.StartsWith("Date1: "))
                        dateTimePicker1.Value = DateTime.Parse(line.Substring(7));
                    else if (line.StartsWith("Date2: "))
                        dateTimePicker2.Value = DateTime.Parse(line.Substring(7));
                    else if (line.StartsWith("TextBox3: "))
                        textBox3.Text = line.Substring(10);
                    else if (line.StartsWith("TextBox4: "))
                        textBox4.Text = line.Substring(10);
                }
            }
        }

        private void LockControls1()
        {
            maskedTextBox1.ReadOnly = true;
            textBox1.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = false;
            textBox4.ReadOnly = false;
            checkBox1.Enabled = false;
            checkBox2.Enabled = false;
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = true;
            button1.Enabled = true; // disable Save button

        }
        private void LockControls2()
        {
            maskedTextBox1.ReadOnly = false;
            textBox1.ReadOnly = false;
            textBox2.ReadOnly = false;
            textBox3.ReadOnly = true;
            textBox4.ReadOnly = true;
            checkBox1.Enabled = true;
            checkBox2.Enabled = true;
            dateTimePicker1.Enabled = true;
            dateTimePicker2.Enabled = false;
            button1.Enabled = true; // disable Save button
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                checkBox2.Checked = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                checkBox1.Checked = false;
            }
        }

        // Empty event handlers
        private void label1_Click(object sender, EventArgs e) { }
        private void Form3_Load(object sender, EventArgs e) { }
        private void panel6_Paint(object sender, PaintEventArgs e) { }
        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
