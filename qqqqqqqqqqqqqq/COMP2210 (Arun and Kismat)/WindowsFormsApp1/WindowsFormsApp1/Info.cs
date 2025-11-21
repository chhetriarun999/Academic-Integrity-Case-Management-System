using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Info : Form
    {
        public static string currentFilePath = "";
        public static bool isReadOnly = false; // Added definition

        public static string userRole;

        private string GetMasterFilePathForCurrentYear()
        {
            string year = DateTime.Now.Year.ToString();
            string folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "COMP2210 Reports"
            );

            Directory.CreateDirectory(folderPath);

            string masterFileName = $"MasterFile_{year}.txt";
            string masterFilePath = Path.Combine(folderPath, masterFileName);

            if (!File.Exists(masterFilePath))
            {
                using (var writer = new StreamWriter(masterFilePath, false))
                {
                    writer.WriteLine("StudentName\tStudentNumber\tStudentEmail\tFacultyName1\tFormDate1\tCourse\tAssignment\tFacultyName2\tTerm\tViolation\tCheck1\tCheck2\tFacultySignature\tFacultyName3\tFormDate2");
                }
            }

            return masterFilePath;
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

            return prompt.ShowDialog() == DialogResult.OK ? inputBox.Text.Trim() : null;
        }





        public Info(string role)
        {
            InitializeComponent();
            userRole = role;
        }
        // BUTTON 1 → Form2
        // BUTTON 1 → Form2 (create new record using current master file)
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("No master file selected. Please click NEW first.");
                return;
            }

            // Open STEP 1 in CREATE mode (new student)
            Form2 form2 = new Form2(
                currentFilePath,
                readOnlyMode: false,
                isEditMode: false,
                studentNumberToLoad: null
            );
            form2.FormClosed += (s, args) => this.Show();
            form2.Show();
            this.Hide();
        }


        // BUTTON 2 → Form3
        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.FormClosed += (s, args) => this.Show();
            form3.Show();
            this.Close();
        }

        // BUTTON 3 → Form4
        private void button3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.FormClosed += (s, args) => this.Show();
            form4.Show();
            this.Close();
        }

        // BUTTON 4 → Form5
        private void button4_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.FormClosed += (s, args) => this.Show();
            form5.Show();
            this.Close();
        }

        // BUTTON 5 → Form6
        private void button5_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.FormClosed += (s, args) => this.Show();
            form6.Show();
            this.Close();
        }

        // CREATE NEW FILE (Button 6)
        // CREATE NEW RECORD (faculty only)
        private void button6_Click(object sender, EventArgs e)
        {
            if (userRole != "faculty")
            {
                MessageBox.Show("Only faculty can create new records.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Get or create the master file for the current year
            string masterFilePath = GetMasterFilePathForCurrentYear();
            currentFilePath = masterFilePath;
            isReadOnly = false;

            // Open STEP 1 (Form2) in CREATE mode for a new student
            Form2 form2 = new Form2(currentFilePath, readOnlyMode: false, isEditMode: false, studentNumberToLoad: null);
            form2.FormClosed += (s, args) => this.Show();
            form2.Show();
            this.Hide();
        }


        // OPEN FILE (Button 7)
        // OPEN existing student record in READ-ONLY mode
        private void button7_Click(object sender, EventArgs e)
        {
            string masterFilePath = GetMasterFilePathForCurrentYear();

            if (!File.Exists(masterFilePath))
            {
                MessageBox.Show("No master file exists yet for this year.");
                return;
            }

            string studentNumber = PromptForStudentNumber("Open Record", "Enter Student Number to open:");
            if (string.IsNullOrWhiteSpace(studentNumber))
                return;

            currentFilePath = masterFilePath;
            isReadOnly = true;

            // Open Form2 in READ-ONLY mode, loading this student's record
            Form2 form2 = new Form2(currentFilePath, readOnlyMode: true, isEditMode: false, studentNumberToLoad: studentNumber);
            form2.FormClosed += (s, args) => this.Show();
            form2.Show();
            this.Hide();
        }

        // EDIT existing student record (faculty only)
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (userRole != "faculty")
            {
                MessageBox.Show("Only faculty can edit records.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string masterFilePath = GetMasterFilePathForCurrentYear();
            if (!File.Exists(masterFilePath))
            {
                MessageBox.Show("No master file exists yet for this year.");
                return;
            }

            string studentNumber = PromptForStudentNumber("Edit Record", "Enter Student Number to edit:");
            if (string.IsNullOrWhiteSpace(studentNumber))
                return;

            currentFilePath = masterFilePath;
            isReadOnly = false;

            // Open Form2 in EDIT mode (not read-only), loading this student
            Form2 form2 = new Form2(currentFilePath, readOnlyMode: false, isEditMode: true, studentNumberToLoad: studentNumber);
            form2.FormClosed += (s, args) => this.Show();
            form2.Show();
            this.Hide();
        }

        private void buttonPythonStats_Click(object sender, EventArgs e)
        {
            // This button acts as DELETE + Python stats

            if (userRole != "faculty")
            {
                MessageBox.Show("Only faculty can delete records.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string masterFilePath = GetMasterFilePathForCurrentYear();
            if (!File.Exists(masterFilePath))
            {
                MessageBox.Show("No master file exists yet for this year.");
                return;
            }

            // 1) Ask which student to delete
            string studentNumber = PromptForStudentNumber(
                "Delete Record",
                "Enter Student Number to delete:"
            );
            if (string.IsNullOrWhiteSpace(studentNumber))
                return;

            string[] allLines = File.ReadAllLines(masterFilePath);

            if (allLines.Length <= 1)
            {
                MessageBox.Show("There are no records to delete.");
                return;
            }

            bool deleted = false;
            var newLines = new System.Collections.Generic.List<string>();

            // Keep header line
            newLines.Add(allLines[0]);

            // Copy all lines except the student's record
            for (int i = 1; i < allLines.Length; i++)
            {
                string line = allLines[i];
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split('\t');
                if (parts.Length >= 2 &&
                    parts[1].Equals(studentNumber, StringComparison.OrdinalIgnoreCase))
                {
                    // Skip this line => DELETED
                    deleted = true;
                    continue;
                }

                newLines.Add(line);
            }

            if (!deleted)
            {
                MessageBox.Show("No record found for student number: " + studentNumber);
                return;
            }

            // Write back updated file (without that student's line)
            File.WriteAllLines(masterFilePath, newLines);
            MessageBox.Show("Record deleted for student number: " + studentNumber);

            // 2) After deleting, run Python stats to show updated totals
            try
            {
                string appFolder = Application.StartupPath;
                string pythonScriptPath = Path.Combine(appFolder, "stats.py");

                if (!File.Exists(pythonScriptPath))
                {
                    MessageBox.Show("Python script 'stats.py' not found in application folder.\n" +
                                    "Make sure stats.py is copied to:\n" + pythonScriptPath);
                    return;
                }

                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = "python";
                psi.Arguments = $"\"{pythonScriptPath}\" \"{masterFilePath}\"";
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;

                using (Process proc = Process.Start(psi))
                {
                    string output = proc.StandardOutput.ReadToEnd();
                    string error = proc.StandardError.ReadToEnd();
                    proc.WaitForExit();

                    if (!string.IsNullOrWhiteSpace(error))
                    {
                        MessageBox.Show("Python error:\n" + error, "Python Stats", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        // Updated stats after deletion
                        MessageBox.Show(output, "Updated Stats", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error running Python: " + ex.Message);
            }
        }


    }
}


