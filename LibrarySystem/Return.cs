using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Return : Form
    {
        private DataTable transactionsTable;
        private string filePath = "transactions.csv";

        private TextBox txtTransactionID;
        private TextBox txtSearch;
        private DateTimePicker dtpReturnDate;
        private Button btnReturn;
        private DataGridView grid;

        public Return()
        {
            InitializeComponent();
            BuildDesign();
            InitializeTable();
            LoadTransactions();

            grid.DataSource = transactionsTable.DefaultView;

            ApplyFilter();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            Text = "Return Transaction";
            Size = new Size(850, 530);
            StartPosition = FormStartPosition.CenterScreen;

            GroupBox groupBox1 = new GroupBox();
            groupBox1.Text = "Return Details";
            groupBox1.Location = new Point(20, 20);
            groupBox1.Size = new Size(790, 140);

            Label lblTransactionID = new Label();
            lblTransactionID.Text = "Transaction ID";
            lblTransactionID.Location = new Point(20, 40);
            lblTransactionID.Size = new Size(120, 25);

            txtTransactionID = new TextBox();
            txtTransactionID.Location = new Point(150, 37);
            txtTransactionID.Size = new Size(220, 27);
            txtTransactionID.ReadOnly = true;

            Label lblReturnDate = new Label();
            lblReturnDate.Text = "Return Date";
            lblReturnDate.Location = new Point(20, 80);
            lblReturnDate.Size = new Size(120, 25);

            dtpReturnDate = new DateTimePicker();
            dtpReturnDate.Location = new Point(150, 77);
            dtpReturnDate.Size = new Size(220, 27);
            dtpReturnDate.Format = DateTimePickerFormat.Short;

            btnReturn = new Button();
            btnReturn.Text = "Return";
            btnReturn.Location = new Point(430, 52);
            btnReturn.Size = new Size(120, 40);
            btnReturn.Click += btnReturn_Click;

            groupBox1.Controls.Add(lblTransactionID);
            groupBox1.Controls.Add(txtTransactionID);
            groupBox1.Controls.Add(lblReturnDate);
            groupBox1.Controls.Add(dtpReturnDate);
            groupBox1.Controls.Add(btnReturn);

            GroupBox groupBox2 = new GroupBox();
            groupBox2.Text = "Borrowed Transactions";
            groupBox2.Location = new Point(20, 180);
            groupBox2.Size = new Size(790, 300);

            Label lblSearch = new Label();
            lblSearch.Text = "Search";
            lblSearch.Location = new Point(20, 35);
            lblSearch.Size = new Size(80, 25);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(100, 32);
            txtSearch.Size = new Size(650, 27);
            txtSearch.TextChanged += txtSearch_TextChanged;

            grid = new DataGridView();
            grid.Location = new Point(20, 75);
            grid.Size = new Size(750, 200);
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.CellClick += grid_CellClick;

            groupBox2.Controls.Add(lblSearch);
            groupBox2.Controls.Add(txtSearch);
            groupBox2.Controls.Add(grid);

            Controls.Add(groupBox1);
            Controls.Add(groupBox2);

            AddReturnButton();
        }

        private void InitializeTable()
        {
            transactionsTable = new DataTable();
            transactionsTable.Columns.Add("No.", typeof(int));
            transactionsTable.Columns.Add("Transaction ID", typeof(string));
            transactionsTable.Columns.Add("Borrower ID", typeof(string));
            transactionsTable.Columns.Add("Book ID", typeof(string));
            transactionsTable.Columns.Add("Date Borrowed", typeof(string));
            transactionsTable.Columns.Add("Date Returned", typeof(string));
            transactionsTable.Columns.Add("Status", typeof(string));
        }

        private void LoadTransactions()
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(',');

                if (parts.Length == 7)
                {
                    transactionsTable.Rows.Add(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        parts[3],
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
                    row["Book ID"] + "," +
                    row["Date Borrowed"] + "," +
                    row["Date Returned"] + "," +
                    row["Status"]
                );
            }

            File.WriteAllText(filePath, sb.ToString());
        }

        private void ApplyFilter()
        {
            string keyword = txtSearch.Text.Trim().Replace("'", "''");

            if (string.IsNullOrWhiteSpace(keyword))
            {
                transactionsTable.DefaultView.RowFilter = "[Status] = 'Borrowed'";
            }
            else
            {
                transactionsTable.DefaultView.RowFilter =
                    "[Status] = 'Borrowed' AND (" +
                    "[Transaction ID] LIKE '%" + keyword + "%' OR " +
                    "[Borrower ID] LIKE '%" + keyword + "%' OR " +
                    "[Book ID] LIKE '%" + keyword + "%')";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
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

            txtTransactionID.Text = selectedView.Row["Transaction ID"].ToString();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTransactionID.Text))
            {
                MessageBox.Show("Please select a transaction first.");
                return;
            }

            foreach (DataRow row in transactionsTable.Rows)
            {
                if (row["Transaction ID"].ToString() == txtTransactionID.Text.Trim())
                {
                    row["Date Returned"] = dtpReturnDate.Value.ToShortDateString();
                    row["Status"] = "Returned";

                    SaveTransactions();
                    ApplyFilter();

                    MessageBox.Show("Book returned successfully.");

                    txtTransactionID.Clear();
                    return;
                }
            }
        }
        private void Return_Load(object sender, EventArgs e)
        {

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
    }
}