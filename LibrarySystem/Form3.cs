using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Form3 : Form
    {
        private DataTable booksTable;
        private int selectedRowIndex = -1;
        private string filePath = "books.csv";
        private string startupAction = "";

        public Form3()
        {
            InitializeComponent();

            // Initialize the DataTable
            booksTable = new DataTable();
            booksTable.Columns.Add("No.", typeof(int));
            booksTable.Columns.Add("Book ID", typeof(string));
            booksTable.Columns.Add("Title", typeof(string));
            booksTable.Columns.Add("Author", typeof(string));

            // Load saved data — if no file exists, load defaults
            LoadBooks();

            // Clear designer columns first to avoid duplicates
            grid1.Columns.Clear();

            // Bind to grid
            grid1.DataSource = booksTable;

            // Grid settings
            grid1.AllowUserToAddRows = false;
            grid1.ReadOnly = true;
            grid1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid1.MultiSelect = false;
            grid1.RowHeadersVisible = false;

            // Wire CellClick for row selection
            grid1.CellClick += new DataGridViewCellEventHandler(grid1_CellContentClick);

            // Disable ALL buttons except Add initially
            btnAdd.Enabled = true;
            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;

            // Disable input fields until Add is clicked
            txtBookID.Enabled = false;
            txtTitle.Enabled = false;
            txtAuthor.Enabled = false;
            txtBookID.ReadOnly = false;
            txtTitle.ReadOnly = false;
            txtAuthor.ReadOnly = false;

            AddReturnButton();
        }

        public Form3(string action) : this()
        {
            startupAction = action;
            ApplyStartupAction();
        }

        // ── LOAD FROM CSV ─────────────────────────────────────────────

        private void LoadBooks()
        {
            if (!File.Exists(filePath))
            {
                // No file yet — load default test data and save them
                booksTable.Rows.Add(1, "B001", "Harry Potter", "J.K. Rowling");
                booksTable.Rows.Add(2, "B002", "The Hobbit", "J.R.R. Tolkien");
                booksTable.Rows.Add(3, "B003", "The Great Gatsby", "F. Scott Fitzgerald");
                booksTable.Rows.Add(4, "B004", "To Kill a Mockingbird", "Harper Lee");
                booksTable.Rows.Add(5, "B005", "1984", "George Orwell");
                SaveBooks();
                return;
            }

            // File exists — read and load each line
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(',');
                if (parts.Length == 4)
                {
                    booksTable.Rows.Add(
                        int.Parse(parts[0].Trim()),
                        parts[1].Trim(),
                        parts[2].Trim(),
                        parts[3].Trim()
                    );
                }
            }
        }

        private void AddReturnButton()
        {
            Button btnBack = new Button();

            btnBack.Name = "btnBack";
            btnBack.Text = "Back to Menu";
            btnBack.Size = new Size(120, 35);
            btnBack.Location = new Point(ClientSize.Width - 140, ClientSize.Height - 50);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Click += btnBack_Click;

            Controls.Add(btnBack);
            btnBack.BringToFront();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void ApplyStartupAction()
        {
            Text = "Book - " + startupAction;

            switch (startupAction.ToLower())
            {
                case "save":
                    btnAdd.PerformClick();
                    break;

                case "search":
                    txtSearch.Focus();
                    break;

                case "update":
                case "delete":
                    grid1.Focus();
                    break;
            }
        }

        // ── SAVE TO CSV ───────────────────────────────────────────────

        private void SaveBooks()
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in booksTable.Rows)
            {
                sb.AppendLine(
                    row["No."] + "," +
                    row["Book ID"] + "," +
                    row["Title"] + "," +
                    row["Author"]
                );
            }
            File.WriteAllText(filePath, sb.ToString());
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void txtBookID_TextChanged(object sender, EventArgs e) { }
        private void txtTitle_TextChanged(object sender, EventArgs e) { }
        private void txtAuthor_TextChanged(object sender, EventArgs e) { }
        private void Form3_Load(object sender, EventArgs e) { }
        private void Form3_Load_1(object sender, EventArgs e) { }

        // ── ADD ───────────────────────────────────────────────────────

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearInputFields();

            txtBookID.Enabled = true;
            txtTitle.Enabled = true;
            txtAuthor.Enabled = true;
            txtBookID.ReadOnly = false;
            txtTitle.ReadOnly = false;
            txtAuthor.ReadOnly = false;

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;

            txtBookID.Focus();
        }

        // ── SAVE ──────────────────────────────────────────────────────

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text) ||
                string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show(
                    "Please fill in all fields before saving.",
                    "Incomplete Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Check for duplicate Book ID
            foreach (DataRow row in booksTable.Rows)
            {
                if (row["Book ID"].ToString() == txtBookID.Text.Trim())
                {
                    MessageBox.Show(
                        "A book with this ID already exists.",
                        "Duplicate ID",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtBookID.Focus();
                    return;
                }
            }

            booksTable.Rows.Add(
                booksTable.Rows.Count + 1,
                txtBookID.Text.Trim(),
                txtTitle.Text.Trim(),
                txtAuthor.Text.Trim()
            );

            // Save to CSV after adding
            SaveBooks();

            MessageBox.Show(
                "Book saved successfully!",
                "Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ClearInputFields();
            DisableInputFields();

            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            selectedRowIndex = -1;
        }

        // ── EDIT ──────────────────────────────────────────────────────

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0)
            {
                MessageBox.Show(
                    "Please select a book from the list to edit.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            txtBookID.Text = booksTable.Rows[selectedRowIndex]["Book ID"].ToString();
            txtTitle.Text = booksTable.Rows[selectedRowIndex]["Title"].ToString();
            txtAuthor.Text = booksTable.Rows[selectedRowIndex]["Author"].ToString();

            txtBookID.Enabled = true;
            txtBookID.ReadOnly = true;
            txtTitle.Enabled = true;
            txtTitle.ReadOnly = false;
            txtAuthor.Enabled = true;
            txtAuthor.ReadOnly = false;

            btnUpdate.Enabled = true;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }

        // ── UPDATE ────────────────────────────────────────────────────

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show(
                    "Please fill in all fields before updating.",
                    "Incomplete Data",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (selectedRowIndex < 0) return;

            booksTable.Rows[selectedRowIndex]["Title"] = txtTitle.Text.Trim();
            booksTable.Rows[selectedRowIndex]["Author"] = txtAuthor.Text.Trim();

            // Save to CSV after updating
            SaveBooks();

            MessageBox.Show(
                "Book updated successfully!",
                "Updated",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ClearInputFields();
            DisableInputFields();

            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            selectedRowIndex = -1;
        }

        // ── DELETE ────────────────────────────────────────────────────

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0)
            {
                MessageBox.Show(
                    "Please select a book from the list to delete.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string title = booksTable.Rows[selectedRowIndex]["Title"].ToString();

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete \"" + title + "\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirm == DialogResult.Yes)
            {
                booksTable.Rows[selectedRowIndex].Delete();
                booksTable.AcceptChanges();

                // Renumber all rows after delete
                int number = 1;
                foreach (DataRow row in booksTable.Rows)
                {
                    row["No."] = number++;
                }

                // Save to CSV after deleting
                SaveBooks();

                MessageBox.Show(
                    "Book deleted successfully!",
                    "Deleted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ClearInputFields();
                DisableInputFields();

                btnSave.Enabled = false;
                btnUpdate.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                selectedRowIndex = -1;
            }
        }

        // ── SEARCH ────────────────────────────────────────────────────

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                booksTable.DefaultView.RowFilter = string.Empty;
            }
            else
            {
                booksTable.DefaultView.RowFilter =
                    "([Book ID] LIKE '%" + keyword + "%' OR " +
                    "[Title] LIKE '%" + keyword + "%' OR " +
                    "[Author] LIKE '%" + keyword + "%')";
            }
        }

        // ── GRID CLICK ────────────────────────────────────────────────

        private void grid1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedRowIndex = e.RowIndex;

                // Load selected row into input fields
                txtBookID.Text = booksTable.Rows[selectedRowIndex]["Book ID"].ToString();
                txtTitle.Text = booksTable.Rows[selectedRowIndex]["Title"].ToString();
                txtAuthor.Text = booksTable.Rows[selectedRowIndex]["Author"].ToString();

                // Show as read-only until Edit is clicked
                txtBookID.Enabled = true;
                txtBookID.ReadOnly = true;
                txtTitle.Enabled = true;
                txtTitle.ReadOnly = true;
                txtAuthor.Enabled = true;
                txtAuthor.ReadOnly = true;

                btnAdd.Enabled = true;
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                btnSave.Enabled = false;
                btnUpdate.Enabled = false;
            }
        }

        // ── HELPERS ───────────────────────────────────────────────────

        private void ClearInputFields()
        {
            txtBookID.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
        }

        private void DisableInputFields()
        {
            txtBookID.Enabled = false;
            txtTitle.Enabled = false;
            txtAuthor.Enabled = false;
        }
    }
}