using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace AcademicIntegrity
{
    public partial class DashboardForm : Form
    {
        public static string currentFilePath = "";
        public static bool isReadOnly = false; // Added definition

        public static string userRole;

        internal static string selectedStudentNumber = "";
        internal static bool HasSelectedCase => !string.IsNullOrWhiteSpace(currentFilePath) && !string.IsNullOrWhiteSpace(selectedStudentNumber) && File.Exists(currentFilePath) && CaseStore.Find(currentFilePath, selectedStudentNumber) != null;
        internal static string SectionFile(string section) => CaseStore.Section(currentFilePath, selectedStudentNumber, section);
        private void OpenStage(Func<Form> factory)
        {
            try
            {
                if (!HasSelectedCase) { MessageBox.Show("Open or save a case first."); return; }
                using (Form form = factory()) form.ShowDialog(this);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException)
            { MessageBox.Show("Unable to open case: " + ex.Message); }
        }
        private void OpenReport(bool edit)
        {
            try
            {
                if (edit && userRole != "faculty") { MessageBox.Show("Only faculty can edit reports."); return; }
                string master = GetMasterFilePathForCurrentYear();
                string student = PromptForStudentNumber(edit ? "Edit Record" : "Open Record", "Enter Student Number:");
                if (string.IsNullOrWhiteSpace(student)) return;
                if (CaseStore.Find(master, student) == null) { MessageBox.Show("No matching case found."); return; }
                currentFilePath = master;
                selectedStudentNumber = student;
                isReadOnly = !edit;
                using (var form = new CaseReportForm(master, !edit, edit, student)) form.ShowDialog(this);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidOperationException)
            { MessageBox.Show("Unable to open case: " + ex.Message); }
        }


        private string GetMasterFilePathForCurrentYear()
        {
            return CaseStore.MasterPath();
        }

        // Simple input dialog to ask for Student Number (or name)
        private string PromptForStudentNumber(string title, string labelText)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterScreen
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = labelText, AutoSize = true };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
            Button confirmation = new Button() { Text = "OK", Left = 200, Width = 80, Top = 80, DialogResult = DialogResult.OK };
            Button cancel = new Button() { Text = "Cancel", Left = 280, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(inputBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(cancel);
            prompt.AcceptButton = confirmation;
            prompt.CancelButton = cancel;

            using (prompt) return prompt.ShowDialog(this) == DialogResult.OK ? inputBox.Text.Trim() : null;
        }





        public DashboardForm(string role)
        {
            InitializeComponent();
            userRole = role;
            currentFilePath = "";
            selectedStudentNumber = "";
            isReadOnly = false;
            Text = "Academic Integrity — Demo Dashboard";
        }
        // BUTTON 1 → CaseReportForm
        // BUTTON 1 → CaseReportForm (create new record using current master file)
        private void button1_Click_1(object sender, EventArgs e)
        {
            OpenStage(() => new CaseReportForm(currentFilePath, userRole != "faculty" || isReadOnly, userRole == "faculty" && !isReadOnly, selectedStudentNumber));
        }


        // BUTTON 2 → StudentFacultyReviewForm
        private void button2_Click(object sender, EventArgs e)
        {
            OpenStage(() => new StudentFacultyReviewForm());
        }

        // BUTTON 3 → DepartmentDeanReviewForm
        private void button3_Click(object sender, EventArgs e)
        {
            OpenStage(() => new DepartmentDeanReviewForm());
        }

        // BUTTON 4 → FacultyCommentsForm
        private void button4_Click(object sender, EventArgs e)
        {
            OpenStage(() => new FacultyCommentsForm());
        }

        // BUTTON 5 → StudentCommentsForm
        private void button5_Click(object sender, EventArgs e)
        {
            OpenStage(() => new StudentCommentsForm());
        }

        // CREATE NEW FILE (Button 6)
        // CREATE NEW RECORD (faculty only)
        private void button6_Click(object sender, EventArgs e)
        {
            if (userRole != "faculty") { MessageBox.Show("Only faculty can create records."); return; }
            try
            {
                currentFilePath = GetMasterFilePathForCurrentYear();
                selectedStudentNumber = "";
                isReadOnly = false;
                using (var form = new CaseReportForm(currentFilePath, false, false, null)) form.ShowDialog(this);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { MessageBox.Show("Unable to create case: " + ex.Message); }
        }


        // OPEN FILE (Button 7)
        // OPEN existing student record in READ-ONLY mode
        private void button7_Click(object sender, EventArgs e)
        {
            OpenReport(false);
        }

        // EDIT existing student record (faculty only)
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            OpenReport(true);
        }

        private void buttonPythonStats_Click(object sender, EventArgs e)
        {
            if (userRole != "faculty") { MessageBox.Show("Only faculty can delete records."); return; }
            try
            {
                string master = GetMasterFilePathForCurrentYear();
                string number = PromptForStudentNumber("Delete Record", "Enter Student Number:");
                if (string.IsNullOrWhiteSpace(number)) return;
                if (CaseStore.Find(master, number) == null) { MessageBox.Show("No matching case found."); return; }
                if (MessageBox.Show("Delete the selected demo case and its sections?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                CaseStore.Delete(master, number);
                if (string.Equals(selectedStudentNumber, number, StringComparison.OrdinalIgnoreCase)) selectedStudentNumber = "";
                MessageBox.Show("Case deleted. Total remaining cases: " + CaseStore.Count(master));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { MessageBox.Show("Unable to delete case: " + ex.Message); }
        }


    }
}


