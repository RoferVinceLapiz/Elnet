using System;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form form)
        {
            this.Hide();

            using (form)
            {
                form.ShowDialog();
            }

            this.Show();
        }

        private void masterfilesToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // This is only a main menu dropdown.
        }

        private void bookToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Form3());
        }

        private void borrowerToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Borrower());
        }

        private void transactionToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Borrow());
        }

        private void reportToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Report("Transaction"));
        }

        private void bookSaveToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Form3("Save"));
        }

        private void bookUpdateToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Form3("Update"));
        }

        private void bookDeleteToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Form3("Delete"));
        }

        private void bookSearchToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Form3("Search"));
        }

        private void borrowerSaveToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Borrower("Save"));
        }

        private void borrowerUpdateToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Borrower("Update"));
        }

        private void borrowerDeleteToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Borrower("Delete"));
        }

        private void borrowerSearchToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Borrower("Search"));
        }

        private void borrowToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Borrow());
        }

        private void returnToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Return());
        }

        private void borrowerReportToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Report("Borrower"));
        }

        private void bookReportToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Report("Book"));
        }

        private void transactionReportToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Report("Transaction"));
        }

        private void exitToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form2_Load(object? sender, EventArgs e)
        {

        }

        // These are for your old Designer event names.
        // Keep them so your program will not error if Designer still uses them.

        private void booksToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Form3());
        }

        private void transactionsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Borrow());
        }

        private void reportsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            OpenChildForm(new Report("Transaction"));
        }
    }
}