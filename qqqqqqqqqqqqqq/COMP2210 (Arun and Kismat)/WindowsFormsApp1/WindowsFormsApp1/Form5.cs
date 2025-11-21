using System;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
            form5_data();
            
            if (Info.userRole !="faculty")
            {
                richTextBox1.ReadOnly = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Make sure the file path from Info form exists
            if (string.IsNullOrEmpty(Info.currentFilePath))
            {
                MessageBox.Show("No file created yet in Info form!");
                return;
            }

            // Faculty inputs
            string facultyComment = richTextBox1.Text;

            if (string.IsNullOrEmpty(facultyComment))
            {
                MessageBox.Show("Please enter a comment before saving!");
                return;
            }

           
            using (StreamWriter write = new StreamWriter(Info.currentFilePath, true))
            {
                write.WriteLine("=== FACULTY COMMENT ===");
                write.WriteLine("Comment: " + facultyComment);
                write.WriteLine();
            }

            // Mark Form5 as completed
          

            MessageBox.Show("Faculty comment saved successfully!");
        }

        private void form5_data()
        {
            if (!string.IsNullOrEmpty(Info.currentFilePath) && File.Exists(Info.currentFilePath))
            {
                string[] lines = File.ReadAllLines(Info.currentFilePath);
                foreach (string line in lines)
                {
                    if (line.StartsWith("Comment: "))
                        richTextBox1.Text = line.Substring(9);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Close();
        }

        // Empty event handlers
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
    }
}
