using System;
using System.IO;
using System.Windows.Forms;

namespace AcademicIntegrity
{
    public partial class CaseReportForm : Form
    {
        private string filePath;
        private bool readOnlyMode;
        private bool isEditMode;
        private string originalStudentNumber;


        // Constructor with parameters
        // New flexible constructor
        public CaseReportForm(string filePath, bool readOnlyMode, bool isEditMode, string studentNumberToLoad)
        {
            InitializeComponent();
            Text = "Case Report — Academic Integrity Demo";

            this.filePath = filePath;
            this.readOnlyMode = readOnlyMode;
            this.isEditMode = isEditMode;
            this.originalStudentNumber = studentNumberToLoad;

            // If we are opening an existing record (view or edit), load it
            if (!string.IsNullOrEmpty(studentNumberToLoad))
            {
                LoadRecordByStudentNumber(studentNumberToLoad);
            }

            // If read-only mode, lock all controls
            if (readOnlyMode || DashboardForm.userRole != "faculty")
            {
                LockControls();
            }
        }

        // =========================
        // SERIALIZER
        // Converts all fields into ONE line (tab-separated)
        // =========================
        private string SerializeCurrentRecord()
        {
            string E(string s) => (s ?? "").Replace("\t", " ").Replace("\r", "").Replace("\n", " ");

            string[] fields =
            {
        E(textBox1.Text), // Student Name
        E(textBox2.Text), // Student Number
        E(textBox3.Text), // Student Email
        E(textBox4.Text), // Faculty Name 1
        dateTimePicker2.Value.ToString("yyyy-MM-dd"),
        E(textBox5.Text), // Course
        E(textBox6.Text), // Assignment
        E(textBox7.Text), // Faculty Name 2
        E(textBox8.Text), // Term
        E(richTextBox2.Text), // Violation
        checkBox1.Checked ? "true" : "false",
        checkBox2.Checked ? "true" : "false",
        E(textBox9.Text),  // Faculty Signature
        E(textBox10.Text), // Faculty Name 3
        dateTimePicker1.Value.ToString("yyyy-MM-dd")
    };

            return string.Join("\t", fields);
        }

        // =========================
        // POPULATE FORM FROM A SINGLE LINE
        // =========================
        private void PopulateFormFromLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return;

            string[] parts = line.Split('\t');
            if (parts.Length < 15) return;

            textBox1.Text = parts[0];
            textBox2.Text = parts[1];
            textBox3.Text = parts[2];
            textBox4.Text = parts[3];

            if (DateTime.TryParse(parts[4], out DateTime d1))
                dateTimePicker2.Value = d1 < dateTimePicker2.MinDate || d1 > dateTimePicker2.MaxDate ? dateTimePicker2.Value : d1;

            textBox5.Text = parts[5];
            textBox6.Text = parts[6];
            textBox7.Text = parts[7];
            textBox8.Text = parts[8];
            richTextBox2.Text = parts[9];

            checkBox1.Checked = parts[10] == "true";
            checkBox2.Checked = parts[11] == "true";

            textBox9.Text = parts[12];
            textBox10.Text = parts[13];

            if (DateTime.TryParse(parts[14], out DateTime d2))
                dateTimePicker1.Value = d2 < dateTimePicker1.MinDate || d2 > dateTimePicker1.MaxDate ? dateTimePicker1.Value : d2;
        }

        // =========================
        // LOAD RECORD BY STUDENT NUMBER
        // =========================
        private void LoadRecordByStudentNumber(string studentNumber)
        {
            string line = CaseStore.Find(filePath, studentNumber);
            if (line == null) throw new InvalidOperationException("No matching case found.");
            PopulateFormFromLine(line);
            originalStudentNumber = line.Split('\t')[1];
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (readOnlyMode || DashboardForm.userRole != "faculty") { MessageBox.Show("This report is read-only."); return; }
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            { MessageBox.Show("Student name and number are required."); return; }
            if (checkBox1.Checked && checkBox2.Checked) { MessageBox.Show("Select only one recommendation."); return; }
            try
            {
                textBox2.Text = textBox2.Text.Trim();
                CaseStore.Save(filePath, SerializeCurrentRecord(), originalStudentNumber, isEditMode);
                DashboardForm.currentFilePath = filePath;
                DashboardForm.selectedStudentNumber = CaseStore.CleanField(textBox2.Text);
                DashboardForm.isReadOnly = false;
                MessageBox.Show("Case report saved.");
                Close();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException)
            { MessageBox.Show("Unable to save report: " + ex.Message); }
        }

        // Navigate to StudentFacultyReviewForm
        private void button3_Click(object sender, EventArgs e)
        {
            if (!DashboardForm.HasSelectedCase) { MessageBox.Show("Save or open a case before continuing."); return; }
            using (var form = new StudentFacultyReviewForm()) form.ShowDialog(this);
        }

        // Example: bring LoginForm to front
        private void form1ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void LockControls()
        {
            textBox1.ReadOnly = true;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            textBox4.ReadOnly = true;
            textBox5.ReadOnly = true;
            textBox6.ReadOnly = true;
            textBox7.ReadOnly = true;
            textBox8.ReadOnly = true;
            textBox9.ReadOnly = true;
            textBox10.ReadOnly = true;
            richTextBox2.ReadOnly = true;

            checkBox1.Enabled = false;
            checkBox2.Enabled = false;
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false;

            button1.Enabled = false; // disable Save button
        }

        // Empty event handlers (placeholders)
        private void checkBox1_CheckedChanged(object sender, EventArgs e) { }
        private void checkBox2_CheckedChanged_1(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
        private void textBox8_TextChanged(object sender, EventArgs e) { }
        private void textBox9_TextChanged(object sender, EventArgs e) { }
        private void textBox10_TextChanged(object sender, EventArgs e) { }
        private void richTextBox2_TextChanged(object sender, EventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
        private void CaseReportForm_Load(object sender, EventArgs e) { }
        private void label11_Click(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
        private void panel4_Paint(object sender, PaintEventArgs e) { }
        private void panel11_Paint(object sender, PaintEventArgs e) { }
        private void panel12_Paint(object sender, PaintEventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e) { }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
