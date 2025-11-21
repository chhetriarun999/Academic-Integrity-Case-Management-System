using System;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            form6_data();

            if (Info.userRole != "student")
            {
                richTextBox1.ReadOnly = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            if (string.IsNullOrEmpty(Info.currentFilePath))
            {
                MessageBox.Show("No file created yet in Info form!");
                return;
            }

            // Faculty inputs
            string comment = richTextBox1.Text;

            if (string.IsNullOrEmpty(comment))
            {
                MessageBox.Show("Please enter a comment before saving!");
                return;
            }


            using (StreamWriter write = new StreamWriter(Info.currentFilePath, true))
            {
                write.WriteLine("=== FORM6 COMMENT ===");
                write.WriteLine("Comment: " + comment);
                write.WriteLine();
            }
           

            MessageBox.Show("Form6 data saved successfully!");
        }

        private void form6_data()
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
            Application.Exit();
        }

        // Empty event handlers
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
    }
}
