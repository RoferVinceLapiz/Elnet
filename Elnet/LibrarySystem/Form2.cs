using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void masterfilesToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form3 booksForm = new Form3();
            booksForm.ShowDialog();
            this.Show();
        }

        private void borrowerToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void transactionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Fully exit the application from the main form
            Application.Exit();
        }

        // Prevent going back to login by also exiting when Form2 is closed
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}