using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace UmojaLearnerMangementSystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Show();
            loginForm.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            // Example hardcoded credentials (replace with DB lookup later)
            string adminEmail = "admin@admin.com";
            string adminPassword = "admin123";

            string studentEmail = "student@student.com";
            string studentPassword = "student123";

            if (email == adminEmail && password == adminPassword)
            {
                // Admin login → open Form4
                Form4 adminForm = new Form4();
                adminForm.Show();
                this.Hide(); // hide Login form
            }
            else if (email == studentEmail && password == studentPassword)
            {
                // Student login → open Form5
                Form5 studentForm = new Form5();
                studentForm.Show();
                this.Hide(); // hide Login form
            }
            else
            {
                // Invalid credentials
                MessageBox.Show("Invalid email or password. Please try again.",
                                "Login Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

    }
    }

    
    

