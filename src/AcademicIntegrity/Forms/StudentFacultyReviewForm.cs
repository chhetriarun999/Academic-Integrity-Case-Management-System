using System;
using System.IO;
using System.Windows.Forms;

namespace AcademicIntegrity
{
    public partial class StudentFacultyReviewForm : Form
    {
        public StudentFacultyReviewForm()
        {
            InitializeComponent();
            Text = "Student and Faculty Review — Academic Integrity Demo";
            form3_data();

            if (DashboardForm.userRole == "student") LockControls2();
            else if (DashboardForm.userRole == "faculty") LockControls1();
            else
            {
                LockControls1();
                textBox3.ReadOnly = true;
                textBox4.ReadOnly = true;
                dateTimePicker2.Enabled = false;
                button1.Enabled = false;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DashboardForm.userRole != "student" && DashboardForm.userRole != "faculty") { MessageBox.Show("This review is read-only."); return; }
            if (!DashboardForm.HasSelectedCase) { MessageBox.Show("Open or save a case first."); return; }
            using (StreamWriter write = new StreamWriter(DashboardForm.SectionFile("student-faculty-review"), false))
            {
                write.WriteLine("=== FORM3 DATA ===");
                write.WriteLine("Masked ID: " + CaseStore.CleanField(maskedTextBox1.Text));
                write.WriteLine("Check 1: " + checkBox1.Checked);
                write.WriteLine("Check 2: " + checkBox2.Checked);
                write.WriteLine("TextBox1: " + CaseStore.CleanField(textBox1.Text));
                write.WriteLine("TextBox2: " + CaseStore.CleanField(textBox2.Text));
                write.WriteLine("Date1: " + dateTimePicker1.Value.ToString("yyyy-MM-dd"));
                write.WriteLine("Date2: " + dateTimePicker2.Value.ToString("yyyy-MM-dd"));
                write.WriteLine("TextBox3: " + CaseStore.CleanField(textBox3.Text));
                write.WriteLine("TextBox4: " + CaseStore.CleanField(textBox4.Text));
                write.WriteLine();
            }

            MessageBox.Show("StudentFacultyReviewForm data saved successfully!");
        }

        private void form3_data()
        {
            if (!string.IsNullOrEmpty(DashboardForm.SectionFile("student-faculty-review")) && File.Exists(DashboardForm.SectionFile("student-faculty-review")))
            {
                string[] lines = File.ReadAllLines(DashboardForm.SectionFile("student-faculty-review"));
                foreach (string line in lines)
                {
                    if (line.StartsWith("Masked ID: ", StringComparison.Ordinal))
                    { maskedTextBox1.Text = line.Substring("Masked ID: ".Length); }
                    else if (line.StartsWith("Check 1: ", StringComparison.Ordinal))
                    { if (bool.TryParse(line.Substring("Check 1: ".Length), out bool parsed)) checkBox1.Checked = parsed; }
                    else if (line.StartsWith("Check 2: ", StringComparison.Ordinal))
                    { if (bool.TryParse(line.Substring("Check 2: ".Length), out bool parsed)) checkBox2.Checked = parsed; }
                    else if (line.StartsWith("TextBox1: ", StringComparison.Ordinal))
                    { textBox1.Text = line.Substring("TextBox1: ".Length); }
                    else if (line.StartsWith("TextBox2: ", StringComparison.Ordinal))
                    { textBox2.Text = line.Substring("TextBox2: ".Length); }
                    else if (line.StartsWith("Date1: ", StringComparison.Ordinal))
                    { if (DateTime.TryParse(line.Substring("Date1: ".Length), out DateTime parsed) && parsed >= dateTimePicker1.MinDate && parsed <= dateTimePicker1.MaxDate) dateTimePicker1.Value = parsed; }
                    else if (line.StartsWith("Date2: ", StringComparison.Ordinal))
                    { if (DateTime.TryParse(line.Substring("Date2: ".Length), out DateTime parsed) && parsed >= dateTimePicker2.MinDate && parsed <= dateTimePicker2.MaxDate) dateTimePicker2.Value = parsed; }
                    else if (line.StartsWith("TextBox3: ", StringComparison.Ordinal))
                    { textBox3.Text = line.Substring("TextBox3: ".Length); }
                    else if (line.StartsWith("TextBox4: ", StringComparison.Ordinal))
                    { textBox4.Text = line.Substring("TextBox4: ".Length); }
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
            using (var form = new DepartmentDeanReviewForm()) form.ShowDialog(this);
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
        private void StudentFacultyReviewForm_Load(object sender, EventArgs e) { }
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
