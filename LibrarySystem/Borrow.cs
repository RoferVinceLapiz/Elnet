using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Borrow : Form
    {
        private DataTable transactionsTable = new DataTable();
        private DataTable borrowersTable = new DataTable();
        private DataTable booksTable = new DataTable();

        private string transactionsPath = "transactions.csv";
        private string borrowersPath = "borrowers.csv";
        private string booksPath = "books.csv";

        private int selectedTransactionRowIndex = -1;

        private TextBox txtTransactionID = null!;
        private ComboBox cmbBorrower = null!;
        private ComboBox cmbBook = null!;
        private DateTimePicker dtpBorrowDate = null!;
        private DateTimePicker dtpReturnDate = null!;
        private Button btnBorrowBook = null!;
        private Button btnReturnBook = null!;
        private Button btnBack = null!;
        private DataGridView grid = null!;

        public Borrow()
        {
            InitializeComponent();

            BuildDesign();

            InitializeTables();
            LoadBorrowers();
            LoadBooks();
            LoadTransactions();

            LoadBorrowerCombo();
            LoadBookCombo();

            grid.DataSource = transactionsTable;
            txtTransactionID.Text = GenerateTransactionID();

            btnReturnBook.Enabled = false;
        }

        private void BuildDesign()
        {
            Controls.Clear();

            Text = "Borrow Transaction";
            Size = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;

            GroupBox groupBox1 = new GroupBox();
            groupBox1.Text = "Borrow Book";
            groupBox1.Location = new Point(20, 20);
            groupBox1.Size = new Size(840, 180);

            Label lblTransactionID = new Label();
            lblTransactionID.Text = "Transaction ID";
            lblTransactionID.Location = new Point(20, 35);
            lblTransactionID.Size = new Size(120, 25);

            txtTransactionID = new TextBox();
            txtTransactionID.Location = new Point(150, 32);
            txtTransactionID.Size = new Size(220, 27);
            txtTransactionID.ReadOnly = true;

            Label lblBorrower = new Label();
            lblBorrower.Text = "Borrower";
            lblBorrower.Location = new Point(20, 75);
            lblBorrower.Size = new Size(120, 25);

            cmbBorrower = new ComboBox();
            cmbBorrower.Location = new Point(150, 72);
            cmbBorrower.Size = new Size(300, 28);
            cmbBorrower.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblBook = new Label();
            lblBook.Text = "Available Book";
            lblBook.Location = new Point(20, 115);
            lblBook.Size = new Size(120, 25);

            cmbBook = new ComboBox();
            cmbBook.Location = new Point(150, 112);
            cmbBook.Size = new Size(300, 28);
            cmbBook.DropDownStyle = ComboBoxStyle.DropDownList;

            Label lblBorrowDate = new Label();
            lblBorrowDate.Text = "Borrow Date";
            lblBorrowDate.Location = new Point(480, 35);
            lblBorrowDate.Size = new Size(110, 25);

            dtpBorrowDate = new DateTimePicker();
            dtpBorrowDate.Location = new Point(600, 32);
            dtpBorrowDate.Size = new Size(180, 27);
            dtpBorrowDate.Format = DateTimePickerFormat.Short;

            Label lblReturnDate = new Label();
            lblReturnDate.Text = "Return Date";
            lblReturnDate.Location = new Point(480, 75);
            lblReturnDate.Size = new Size(110, 25);

            dtpReturnDate = new DateTimePicker();
            dtpReturnDate.Location = new Point(600, 72);
            dtpReturnDate.Size = new Size(180, 27);
            dtpReturnDate.Format = DateTimePickerFormat.Short;

            btnBorrowBook = new Button();
            btnBorrowBook.Text = "Borrow Book";
            btnBorrowBook.Location = new Point(500, 120);
            btnBorrowBook.Size = new Size(130, 35);
            btnBorrowBook.Click += btnBorrowBook_Click;

            btnReturnBook = new Button();
            btnReturnBook.Text = "Return Book";
            btnReturnBook.Location = new Point(650, 120);
            btnReturnBook.Size = new Size(130, 35);
            btnReturnBook.Click += btnReturnBook_Click;

            groupBox1.Controls.Add(lblTransactionID);
            groupBox1.Controls.Add(txtTransactionID);
            groupBox1.Controls.Add(lblBorrower);
            groupBox1.Controls.Add(cmbBorrower);
            groupBox1.Controls.Add(lblBook);
            groupBox1.Controls.Add(cmbBook);
            groupBox1.Controls.Add(lblBorrowDate);
            groupBox1.Controls.Add(dtpBorrowDate);
            groupBox1.Controls.Add(lblReturnDate);
            groupBox1.Controls.Add(dtpReturnDate);
            groupBox1.Controls.Add(btnBorrowBook);
            groupBox1.Controls.Add(btnReturnBook);

            GroupBox groupBox2 = new GroupBox();
            groupBox2.Text = "Transaction List";
            groupBox2.Location = new Point(20, 220);
            groupBox2.Size = new Size(840, 250);

            grid = new DataGridView();
            grid.Location = new Point(20, 30);
            grid.Size = new Size(800, 200);
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.CellClick += grid_CellClick;

            groupBox2.Controls.Add(grid);

            btnBack = new Button();
            btnBack.Text = "Back to Menu";
            btnBack.Size = new Size(120, 35);
            btnBack.Location = new Point(740, 480);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Click += btnBack_Click;

            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(btnBack);
        }

        private void InitializeTables()
        {
            borrowersTable.Columns.Add("No.", typeof(int));
            borrowersTable.Columns.Add("Borrower ID", typeof(string));
            borrowersTable.Columns.Add("Name", typeof(string));
            borrowersTable.Columns.Add("Contact", typeof(string));
            borrowersTable.Columns.Add("Address", typeof(string));

            booksTable.Columns.Add("No.", typeof(int));
            booksTable.Columns.Add("Book ID", typeof(string));
            booksTable.Columns.Add("Title", typeof(string));
            booksTable.Columns.Add("Author", typeof(string));

            transactionsTable.Columns.Add("No.", typeof(int));
            transactionsTable.Columns.Add("Transaction ID", typeof(string));
            transactionsTable.Columns.Add("Borrower ID", typeof(string));
            transactionsTable.Columns.Add("Borrower Name", typeof(string));
            transactionsTable.Columns.Add("Book ID", typeof(string));
            transactionsTable.Columns.Add("Book Title", typeof(string));
            transactionsTable.Columns.Add("Date Borrowed", typeof(string));
            transactionsTable.Columns.Add("Date Returned", typeof(string));
            transactionsTable.Columns.Add("Status", typeof(string));
        }

        private void LoadBorrowers()
        {
            if (!File.Exists(borrowersPath))
            {
                return;
            }

            string[] lines = File.ReadAllLines(borrowersPath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');

                if (parts.Length == 5)
                {
                    borrowersTable.Rows.Add(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        parts[3],
                        parts[4]
                    );
                }
            }
        }

        private void LoadBooks()
        {
            if (!File.Exists(booksPath))
            {
                return;
            }

            string[] lines = File.ReadAllLines(booksPath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');

                if (parts.Length == 4)
                {
                    booksTable.Rows.Add(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        parts[3]
                    );
                }
            }
        }

        private void LoadTransactions()
        {
            if (!File.Exists(transactionsPath))
            {
                return;
            }

            string[] lines = File.ReadAllLines(transactionsPath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');

                if (parts.Length == 9)
                {
                    transactionsTable.Rows.Add(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        parts[3],
                        parts[4],
                        parts[5],
                        parts[6],
                        parts[7],
                        parts[8]
                    );
                }
                else if (parts.Length == 7)
                {
                    transactionsTable.Rows.Add(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        "",
                        parts[3],
                        "",
                        parts[4],
                        parts[5],
                        parts[6]
                    );
                }
            }
        }

        private void SaveTransactions()
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in transactionsTable.Rows)
            {
                sb.AppendLine(
                    row["No."] + "," +
                    row["Transaction ID"] + "," +
                    row["Borrower ID"] + "," +
                    row["Borrower Name"] + "," +
                    row["Book ID"] + "," +
                    row["Book Title"] + "," +
                    row["Date Borrowed"] + "," +
                    row["Date Returned"] + "," +
                    row["Status"]
                );
            }

            File.WriteAllText(transactionsPath, sb.ToString());
        }

        private void LoadBorrowerCombo()
        {
            cmbBorrower.Items.Clear();

            foreach (DataRow row in borrowersTable.Rows)
            {
                cmbBorrower.Items.Add(row["Borrower ID"] + " - " + row["Name"]);
            }

            if (cmbBorrower.Items.Count > 0)
            {
                cmbBorrower.SelectedIndex = 0;
            }
        }

        private void LoadBookCombo()
        {
            cmbBook.Items.Clear();

            foreach (DataRow row in booksTable.Rows)
            {
                string bookID = row["Book ID"].ToString() ?? "";
                string title = row["Title"].ToString() ?? "";

                if (!IsBookCurrentlyBorrowed(bookID))
                {
                    cmbBook.Items.Add(bookID + " - " + title);
                }
            }

            if (cmbBook.Items.Count > 0)
            {
                cmbBook.SelectedIndex = 0;
            }
        }

        private bool IsBookCurrentlyBorrowed(string bookID)
        {
            foreach (DataRow row in transactionsTable.Rows)
            {
                if (row["Book ID"].ToString() == bookID &&
                    row["Status"].ToString() == "Borrowed")
                {
                    return true;
                }
            }

            return false;
        }

        private void btnBorrowBook_Click(object? sender, EventArgs e)
        {
            if (cmbBorrower.SelectedItem == null)
            {
                MessageBox.Show("Please select a borrower.");
                return;
            }

            if (cmbBook.SelectedItem == null)
            {
                MessageBox.Show("No available book to borrow.");
                return;
            }

            string borrowerText = cmbBorrower.SelectedItem.ToString() ?? "";
            string bookText = cmbBook.SelectedItem.ToString() ?? "";

            string borrowerID = borrowerText.Split('-')[0].Trim();
            string borrowerName = borrowerText.Contains("-") ? borrowerText.Substring(borrowerText.IndexOf("-") + 1).Trim() : "";

            string bookID = bookText.Split('-')[0].Trim();
            string bookTitle = bookText.Contains("-") ? bookText.Substring(bookText.IndexOf("-") + 1).Trim() : "";

            if (IsBookCurrentlyBorrowed(bookID))
            {
                MessageBox.Show("This book is already borrowed.");
                LoadBookCombo();
                return;
            }

            transactionsTable.Rows.Add(
                transactionsTable.Rows.Count + 1,
                txtTransactionID.Text.Trim(),
                borrowerID,
                borrowerName,
                bookID,
                bookTitle,
                dtpBorrowDate.Value.ToShortDateString(),
                "",
                "Borrowed"
            );

            SaveTransactions();

            MessageBox.Show("Book borrowed successfully.");

            txtTransactionID.Text = GenerateTransactionID();
            selectedTransactionRowIndex = -1;
            btnReturnBook.Enabled = false;

            LoadBookCombo();
        }

        private void grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataRowView selectedView = grid.Rows[e.RowIndex].DataBoundItem as DataRowView;

            if (selectedView == null)
            {
                return;
            }

            selectedTransactionRowIndex = transactionsTable.Rows.IndexOf(selectedView.Row);

            string status = selectedView.Row["Status"].ToString() ?? "";

            if (status == "Borrowed")
            {
                btnReturnBook.Enabled = true;
            }
            else
            {
                btnReturnBook.Enabled = false;
            }
        }

        private void btnReturnBook_Click(object? sender, EventArgs e)
        {
            if (selectedTransactionRowIndex < 0)
            {
                MessageBox.Show("Please select a borrowed transaction first.");
                return;
            }

            string status = transactionsTable.Rows[selectedTransactionRowIndex]["Status"].ToString() ?? "";

            if (status != "Borrowed")
            {
                MessageBox.Show("This book is already returned.");
                return;
            }

            transactionsTable.Rows[selectedTransactionRowIndex]["Date Returned"] = dtpReturnDate.Value.ToShortDateString();
            transactionsTable.Rows[selectedTransactionRowIndex]["Status"] = "Returned";

            SaveTransactions();

            MessageBox.Show("Book returned successfully.");

            selectedTransactionRowIndex = -1;
            btnReturnBook.Enabled = false;

            LoadBookCombo();
        }

        private string GenerateTransactionID()
        {
            int nextNumber = transactionsTable.Rows.Count + 1;
            return "T" + nextNumber.ToString("000");
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void Borrow_Load(object? sender, EventArgs e)
        {

        }
    }
}