using System;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            form4_data(); 
            if (Info.userRole!="department")
            {
                lockControls();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Info.currentFilePath))
            {
                MessageBox.Show("No file created yet in Info form!");
                return;
            }

            // Department Chair inputs
            bool deptYes = checkBox1.Checked;
            bool deptNo = checkBox2.Checked;
            string deptExplain = textBox2.Text;
            string deptComment = textBox1.Text;
            string deanSignature = textBox3.Text;
            string deanName = textBox4.Text;
            string deptDateFilled = dateTimePicker2.Value.ToString("yyyy-MM-dd");

            // Dean inputs
            bool deanYes = checkBox4.Checked;
            bool deanNo = checkBox3.Checked;
            string deanExplain = textBox5.Text;
            string deanComment = textBox6.Text;
            string deanSignature2 = textBox7.Text;
            string deanName2 = textBox8.Text;
            string deanDateFilled = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // Validation
            if (deptNo && string.IsNullOrEmpty(deptComment))
            {
                MessageBox.Show("Please provide Department Chair comments when selecting No!");
                return;
            }
            if (deanNo && string.IsNullOrEmpty(deanComment))
            {
                MessageBox.Show("Please provide Dean comments when selecting No!");
                return;
            }

            using (StreamWriter write = new StreamWriter(Info.currentFilePath, true))
            {
                write.WriteLine("=== DEPARTMENT CHAIR SECTION ===");
                write.WriteLine("Dept Yes: " + deptYes);
                write.WriteLine("Dept No: " + deptNo);
                write.WriteLine("Dept Explanation: " + deptExplain);
                write.WriteLine("Dept Comment: " + deptComment);
                write.WriteLine("Dean Signature: " + deanSignature);
                write.WriteLine("Dean Name: " + deanName);
                write.WriteLine("Dept Date Filled: " + deptDateFilled);
                write.WriteLine();

                write.WriteLine("=== DEAN SECTION ===");
                write.WriteLine("Dean Yes: " + deanYes);
                write.WriteLine("Dean No: " + deanNo);
                write.WriteLine("Dean Explanation: " + deanExplain);
                write.WriteLine("Dean Comment: " + deanComment);
                write.WriteLine("Signature: " + deanSignature2);
                write.WriteLine("Name: " + deanName2);
                write.WriteLine("Dean Date Filled: " + deanDateFilled);
                write.WriteLine();
            }

        
            MessageBox.Show("Form4 data saved successfully!");
        }

        private void form4_data()
        {
            if (!string.IsNullOrEmpty(Info.currentFilePath) && File.Exists(Info.currentFilePath))
            {
                string[] lines = File.ReadAllLines(Info.currentFilePath);
                foreach (string line in lines)
                {
                    if (line.StartsWith("Dept Yes: "))
                        checkBox1.Checked = bool.Parse(line.Substring(10));
                    else if (line.StartsWith("Dept No: "))
                        checkBox2.Checked = bool.Parse(line.Substring(9));
                    else if (line.StartsWith("Dept Explanation: "))
                        textBox2.Text = line.Substring(17);
                    else if (line.StartsWith("Dept Comment: "))
                        textBox1.Text = line.Substring(14);
                    else if (line.StartsWith("Dean Signature: "))
                        textBox3.Text = line.Substring(15);
                    else if (line.StartsWith("Dean Name: "))
                        textBox4.Text = line.Substring(11);
                    else if (line.StartsWith("Dept Date Filled: "))
                        dateTimePicker2.Value = DateTime.Parse(line.Substring(18));
                    else if (line.StartsWith("Dean Yes: "))
                        checkBox4.Checked = bool.Parse(line.Substring(10));
                    else if (line.StartsWith("Dean No: "))
                        checkBox3.Checked = bool.Parse(line.Substring(9));
                    else if (line.StartsWith("Dean Explanation: "))
                        textBox5.Text = line.Substring(17);
                    else if (line.StartsWith("Dean Comment: "))
                        textBox6.Text = line.Substring(14);
                    else if (line.StartsWith("Signature: "))
                        textBox7.Text = line.Substring(11);
                    else if (line.StartsWith("Name: "))
                        textBox8.Text = line.Substring(6);
                    else if (line.StartsWith("Dean Date Filled: "))
                        dateTimePicker1.Value = DateTime.Parse(line.Substring(18));
                }
            }
        }
        private void lockControls()
        {
            
            textBox1.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox4.ReadOnly = true;
            textBox5.ReadOnly = true;
            textBox6.ReadOnly = true;
            textBox7.ReadOnly = true;
            textBox8.ReadOnly = true;
            checkBox1.Enabled = false;
            checkBox2.Enabled = false;
            checkBox3.Enabled =false;
            checkBox4.Enabled = false;
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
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
                textBox2.ReadOnly = false;
            }
            else
            {
                textBox2.ReadOnly = true;
                
            }
        }
        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                checkBox4.Checked = false;
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                checkBox3.Checked = false;
                textBox5.ReadOnly = false;
            }
            else
            {
                textBox5.ReadOnly = true;

            }
        }

        // Empty event handlers
        private void Form4_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label22_Click(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
        private void label27_Click(object sender, EventArgs e) { }
        private void textBox8_TextChanged(object sender, EventArgs e) { }
 
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e) { }
 
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void label17_Click(object sender, EventArgs e) { }
    }
}
