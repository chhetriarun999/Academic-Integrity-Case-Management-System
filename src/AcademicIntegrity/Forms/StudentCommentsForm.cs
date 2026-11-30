using System;
using System.IO;
using System.Windows.Forms;

namespace AcademicIntegrity
{
    public partial class StudentCommentsForm : Form
    {
        public StudentCommentsForm()
        {
            InitializeComponent();
            Text = "Student Comments — Academic Integrity Demo";
            form6_data();

            if (DashboardForm.userRole != "student")
            {
                richTextBox1.ReadOnly = true;
                button1.Enabled = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DashboardForm.userRole != "student") { MessageBox.Show("This section is read-only."); return; }
            if (!DashboardForm.HasSelectedCase) { MessageBox.Show("Open or save a case first."); return; }
            if (string.IsNullOrWhiteSpace(richTextBox1.Text)) { MessageBox.Show("Enter a comment before saving."); return; }
            try
            {
                File.WriteAllText(DashboardForm.SectionFile("student-comments"), richTextBox1.Text);
                MessageBox.Show("Comment saved.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            { MessageBox.Show("Unable to save comment: " + ex.Message); }
        }

        private void form6_data()
        {
            if (!DashboardForm.HasSelectedCase) return;
            string path = DashboardForm.SectionFile("student-comments");
            if (File.Exists(path)) richTextBox1.Text = File.ReadAllText(path);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Empty event handlers
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
    }
}
