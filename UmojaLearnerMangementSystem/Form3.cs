using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UmojaLearnerMangementSystem
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            Form loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Show();
            loginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();
            string surname = textBox2.Text.Trim();
            string email = textBox3.Text.Trim();
            string password = textBox4.Text;
            string confirmPassword = textBox5.Text;

            // Validation rules
            if (string.IsNullOrWhiteSpace(name) || !char.IsUpper(name[0]))
            {
                MessageBox.Show("Name must start with a capital letter.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(surname) || !char.IsUpper(surname[0]))
            {
                MessageBox.Show("Surname must start with a capital letter.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 8 || !password.Any(char.IsUpper) || !password.Any(char.IsLower)
                || !password.Any(char.IsDigit) || !password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                MessageBox.Show("Password must be at least 8 characters long and include " +
                                "uppercase, lowercase, digit, and special character.",
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If all validations pass
            MessageBox.Show("Registration successful! Now login.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Navigate to Form2 (Login form)
            Form2 loginForm = new Form2();
            loginForm.Show();
            this.Hide(); // hide Register form
        }
    }
    }

