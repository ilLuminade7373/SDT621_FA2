using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UmojaLearnerMangementSystem
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Read marks from textboxes
            int mark1, mark2, mark3, mark4;

            // Validate inputs
            if (!int.TryParse(textBox1.Text, out mark1) ||
                !int.TryParse(textBox2.Text, out mark2) ||
                !int.TryParse(textBox3.Text, out mark3) ||
                !int.TryParse(textBox4.Text, out mark4))
            {
                MessageBox.Show("Please enter valid numeric marks in all fields.");
                return;
            }

            // Display marks in labels
            label2.Text = mark1.ToString();
            label3.Text = mark2.ToString();
            label4.Text = mark3.ToString();
            label5.Text = mark4.ToString();

            // Calculate average
            double average = (mark1 + mark2 + mark3 + mark4) / 4.0;

            // Show average in label6
            label6.Text = $"Average: {average:F1}";
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
            saveDialog.Title = "Save your PDF";
            saveDialog.FileName = "MarksReport.pdf";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                string pdfContent = BuildMinimalPdf("John Doe", 85);

                File.WriteAllText(saveDialog.FileName, pdfContent, Encoding.ASCII);

                MessageBox.Show("Your PDF is ready!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string BuildMinimalPdf(string name, int marks)
        {
            // Very basic PDF structure
            string text = $"Name: {name}  Marks: {marks}";

            // Coordinates for text placement
            string pdf = @"%PDF-1.4
1 0 obj
<< /Type /Catalog /Pages 2 0 R >>
endobj
2 0 obj
<< /Type /Pages /Kids [3 0 R] /Count 1 >>
endobj
3 0 obj
<< /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>
endobj
4 0 obj
<< /Length 44 >>
stream
BT
/F1 24 Tf
100 700 Td
(" + text + @") Tj
ET
endstream
endobj
5 0 obj
<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>
endobj
xref
0 6
0000000000 65535 f 
0000000010 00000 n 
0000000060 00000 n 
0000000117 00000 n 
0000000270 00000 n 
0000000390 00000 n 
trailer
<< /Size 6 /Root 1 0 R >>
startxref
490
%%EOF";

            return pdf;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form loginForm = new Form4();
            loginForm.FormClosed += (s, args) => this.Show();
            loginForm.Show();
            this.Hide();
        }
    }
}
