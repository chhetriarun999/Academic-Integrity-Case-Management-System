using System;
using System.IO;
using System.Windows.Forms;

namespace AcademicIntegrity
{
    public partial class DepartmentDeanReviewForm : Form
    {
        public DepartmentDeanReviewForm()
        {
            InitializeComponent();
            Text = "Department and Dean Review — Academic Integrity Demo";
            form4_data(); 
            if (DashboardForm.userRole!="department")
            {
                lockControls();
                button1.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DashboardForm.userRole != "department") { MessageBox.Show("This review is read-only."); return; }
            if (!DashboardForm.HasSelectedCase) { MessageBox.Show("Open or save a case first."); return; }
            if (string.IsNullOrEmpty(DashboardForm.SectionFile("department-dean-review")))
            {
                MessageBox.Show("No file created yet in DashboardForm form!");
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

            using (StreamWriter write = new StreamWriter(DashboardForm.SectionFile("department-dean-review"), false))
            {
                write.WriteLine("=== DEPARTMENT CHAIR SECTION ===");
                write.WriteLine("Dept Yes: " + deptYes);
                write.WriteLine("Dept No: " + deptNo);
                write.WriteLine("Dept Explanation: " + CaseStore.CleanField(deptExplain));
                write.WriteLine("Dept Comment: " + CaseStore.CleanField(deptComment));
                write.WriteLine("Dean Signature: " + CaseStore.CleanField(deanSignature));
                write.WriteLine("Dean Name: " + CaseStore.CleanField(deanName));
                write.WriteLine("Dept Date Filled: " + deptDateFilled);
                write.WriteLine();

                write.WriteLine("=== DEAN SECTION ===");
                write.WriteLine("Dean Yes: " + deanYes);
                write.WriteLine("Dean No: " + deanNo);
                write.WriteLine("Dean Explanation: " + CaseStore.CleanField(deanExplain));
                write.WriteLine("Dean Comment: " + CaseStore.CleanField(deanComment));
                write.WriteLine("Signature: " + CaseStore.CleanField(deanSignature2));
                write.WriteLine("Name: " + CaseStore.CleanField(deanName2));
                write.WriteLine("Dean Date Filled: " + deanDateFilled);
                write.WriteLine();
            }

        
            MessageBox.Show("DepartmentDeanReviewForm data saved successfully!");
        }

        private void form4_data()
        {
            if (!string.IsNullOrEmpty(DashboardForm.SectionFile("department-dean-review")) && File.Exists(DashboardForm.SectionFile("department-dean-review")))
            {
                string[] lines = File.ReadAllLines(DashboardForm.SectionFile("department-dean-review"));
                foreach (string line in lines)
                {
                    if (line.StartsWith("Dept Yes: ", StringComparison.Ordinal))
                    { if (bool.TryParse(line.Substring("Dept Yes: ".Length), out bool parsed)) checkBox1.Checked = parsed; }
                    else if (line.StartsWith("Dept No: ", StringComparison.Ordinal))
                    { if (bool.TryParse(line.Substring("Dept No: ".Length), out bool parsed)) checkBox2.Checked = parsed; }
                    else if (line.StartsWith("Dept Explanation: ", StringComparison.Ordinal))
                    { textBox2.Text = line.Substring("Dept Explanation: ".Length); }
                    else if (line.StartsWith("Dept Comment: ", StringComparison.Ordinal))
                    { textBox1.Text = line.Substring("Dept Comment: ".Length); }
                    else if (line.StartsWith("Dean Signature: ", StringComparison.Ordinal))
                    { textBox3.Text = line.Substring("Dean Signature: ".Length); }
                    else if (line.StartsWith("Dean Name: ", StringComparison.Ordinal))
                    { textBox4.Text = line.Substring("Dean Name: ".Length); }
                    else if (line.StartsWith("Dept Date Filled: ", StringComparison.Ordinal))
                    { if (DateTime.TryParse(line.Substring("Dept Date Filled: ".Length), out DateTime parsed) && parsed >= dateTimePicker2.MinDate && parsed <= dateTimePicker2.MaxDate) dateTimePicker2.Value = parsed; }
                    else if (line.StartsWith("Dean Yes: ", StringComparison.Ordinal))
                    { if (bool.TryParse(line.Substring("Dean Yes: ".Length), out bool parsed)) checkBox4.Checked = parsed; }
                    else if (line.StartsWith("Dean No: ", StringComparison.Ordinal))
                    { if (bool.TryParse(line.Substring("Dean No: ".Length), out bool parsed)) checkBox3.Checked = parsed; }
                    else if (line.StartsWith("Dean Explanation: ", StringComparison.Ordinal))
                    { textBox5.Text = line.Substring("Dean Explanation: ".Length); }
                    else if (line.StartsWith("Dean Comment: ", StringComparison.Ordinal))
                    { textBox6.Text = line.Substring("Dean Comment: ".Length); }
                    else if (line.StartsWith("Signature: ", StringComparison.Ordinal))
                    { textBox7.Text = line.Substring("Signature: ".Length); }
                    else if (line.StartsWith("Name: ", StringComparison.Ordinal))
                    { textBox8.Text = line.Substring("Name: ".Length); }
                    else if (line.StartsWith("Dean Date Filled: ", StringComparison.Ordinal))
                    { if (DateTime.TryParse(line.Substring("Dean Date Filled: ".Length), out DateTime parsed) && parsed >= dateTimePicker1.MinDate && parsed <= dateTimePicker1.MaxDate) dateTimePicker1.Value = parsed; }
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
            using (var form = new FacultyCommentsForm()) form.ShowDialog(this);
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
            if (checkBox3.Checked) checkBox4.Checked = false;
            textBox5.ReadOnly = DashboardForm.userRole != "department" || !checkBox3.Checked;
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked) checkBox3.Checked = false;
            textBox5.ReadOnly = DashboardForm.userRole != "department" || !checkBox3.Checked;
        }

        // Empty event handlers
        private void DepartmentDeanReviewForm_Load(object sender, EventArgs e) { }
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
