using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UmojaLearnerMangementSystem
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form loginForm = new Form5();
            loginForm.FormClosed += (s, args) => this.Show();
            loginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Show a message box when the button is clicked
            MessageBox.Show("Thank you for enrolling!",
                            "Registration Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Show a message box when the button is clicked
            MessageBox.Show("Thank you for registering!",
                            "Registration Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
    }
}
