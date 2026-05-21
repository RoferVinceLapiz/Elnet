using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Report : Form
    {
        private string reportType;
        private DataTable reportTable = new DataTable();

        private TextBox txtSearch = null!;
        private DataGridView grid = null!;
        private Button btnRefresh = null!;
        private Button btnBack = null!;

        public Report() : this("Book")
        {

        }

        public Report(string type)
        {
            reportType = type;

            InitializeComponent();
            BuildDesign();
            LoadReport();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            Text = reportType + " Report";
            Size = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label();
            lblTitle.Text = reportType + " Report";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(350, 35);

            Label lblSearch = new Label();
            lblSearch.Text = "Search";
            lblSearch.Location = new Point(20, 75);
            lblSearch.Size = new Size(80, 25);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(100, 72);
            txtSearch.Size = new Size(600, 27);
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.TextChanged += txtSearch_TextChanged;

            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(720, 70);
            btnRefresh.Size = new Size(120, 30);
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Click += btnRefresh_Click;

            grid = new DataGridView();
            grid.Location = new Point(20, 120);
            grid.Size = new Size(840, 350);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnBack = new Button();
            btnBack.Text = "Back to Menu";
            btnBack.Size = new Size(120, 35);
            btnBack.Location = new Point(740, 480);
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Click += btnBack_Click;

            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnRefresh);
            Controls.Add(grid);
            Controls.Add(btnBack);
        }

        private void LoadReport()
        {
            reportTable = new DataTable();

            if (reportType == "Book")
            {
                LoadBookReport();
            }
            else if (reportType == "Borrower")
            {
                LoadBorrowerReport();
            }
            else if (reportType == "Transaction")
            {
                LoadTransactionReport();
            }

            grid.DataSource = reportTable;
        }

        private void LoadBookReport()
        {
            reportTable.Columns.Add("No.", typeof(int));
            reportTable.Columns.Add("Book ID", typeof(string));
            reportTable.Columns.Add("Title", typeof(string));
            reportTable.Columns.Add("Author", typeof(string));

            string filePath = "books.csv";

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

                if (parts.Length == 4)
                {
                    reportTable.Rows.Add(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        parts[3]
                    );
                }
            }
        }

        private void LoadBorrowerReport()
        {
            reportTable.Columns.Add("No.", typeof(int));
            reportTable.Columns.Add("Borrower ID", typeof(string));
            reportTable.Columns.Add("Name", typeof(string));
            reportTable.Columns.Add("Contact", typeof(string));
            reportTable.Columns.Add("Address", typeof(string));

            string filePath = "borrowers.csv";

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

                if (parts.Length == 5)
                {
                    reportTable.Rows.Add(
                        int.Parse(parts[0]),
                        parts[1],
                        parts[2],
                        parts[3],
                        parts[4]
                    );
                }
            }
        }

        private void LoadTransactionReport()
        {
            reportTable.Columns.Add("No.", typeof(int));
            reportTable.Columns.Add("Transaction ID", typeof(string));
            reportTable.Columns.Add("Borrower ID", typeof(string));
            reportTable.Columns.Add("Borrower Name", typeof(string));
            reportTable.Columns.Add("Book ID", typeof(string));
            reportTable.Columns.Add("Book Title", typeof(string));
            reportTable.Columns.Add("Date Borrowed", typeof(string));
            reportTable.Columns.Add("Date Returned", typeof(string));
            reportTable.Columns.Add("Status", typeof(string));

            string filePath = "transactions.csv";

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

                // New transaction format: 9 columns
                if (parts.Length == 9)
                {
                    reportTable.Rows.Add(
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

                // Old transaction format: 7 columns
                else if (parts.Length == 7)
                {
                    reportTable.Rows.Add(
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

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().Replace("'", "''");

            if (string.IsNullOrWhiteSpace(keyword))
            {
                reportTable.DefaultView.RowFilter = "";
                return;
            }

            if (reportType == "Book")
            {
                reportTable.DefaultView.RowFilter =
                    "[Book ID] LIKE '%" + keyword + "%' OR " +
                    "[Title] LIKE '%" + keyword + "%' OR " +
                    "[Author] LIKE '%" + keyword + "%'";
            }
            else if (reportType == "Borrower")
            {
                reportTable.DefaultView.RowFilter =
                    "[Borrower ID] LIKE '%" + keyword + "%' OR " +
                    "[Name] LIKE '%" + keyword + "%' OR " +
                    "[Contact] LIKE '%" + keyword + "%' OR " +
                    "[Address] LIKE '%" + keyword + "%'";
            }
            else if (reportType == "Transaction")
            {
                reportTable.DefaultView.RowFilter =
                    "[Transaction ID] LIKE '%" + keyword + "%' OR " +
                    "[Borrower ID] LIKE '%" + keyword + "%' OR " +
                    "[Borrower Name] LIKE '%" + keyword + "%' OR " +
                    "[Book ID] LIKE '%" + keyword + "%' OR " +
                    "[Book Title] LIKE '%" + keyword + "%' OR " +
                    "[Date Borrowed] LIKE '%" + keyword + "%' OR " +
                    "[Date Returned] LIKE '%" + keyword + "%' OR " +
                    "[Status] LIKE '%" + keyword + "%'";
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadReport();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void Report_Load(object? sender, EventArgs e)
        {

        }
    }
}