using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Borrower : Form
    {
        private DataTable borrowersTable;
        private int selectedRowIndex = -1;
        private string filePath = "borrowers.csv";
        private string startupAction = "";

        private TextBox txtBorrowerID;
        private TextBox txtName;
        private TextBox txtContact;
        private TextBox txtAddress;
        private TextBox txtSearch;

        private Button btnAdd;
        private Button btnSave;
        private Button btnEdit;
        private Button btnUpdate;
        private Button btnDelete;

        private DataGridView grid;

        public Borrower() : this("")
        {

        }

        public Borrower(string action)
        {
            startupAction = action;

            InitializeComponent();
            BuildDesign();
            InitializeTable();
            LoadBorrowers();

            grid.DataSource = borrowersTable;

            DisableInputFields();

            btnAdd.Enabled = true;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            ApplyStartupAction();
        }

        private void BuildDesign()
        {
            Controls.Clear();

            Text = "Borrower";
            Size = new Size(800, 550);
            StartPosition = FormStartPosition.CenterScreen;

            GroupBox groupBox1 = new GroupBox();
            groupBox1.Text = "Borrower Details";
            groupBox1.Location = new Point(20, 20);
            groupBox1.Size = new Size(740, 170);

            Label lblBorrowerID = new Label();
            lblBorrowerID.Text = "Borrower ID";
            lblBorrowerID.Location = new Point(20, 35);
            lblBorrowerID.Size = new Size(100, 25);

            txtBorrowerID = new TextBox();
            txtBorrowerID.Location = new Point(130, 32);
            txtBorrowerID.Size = new Size(220, 27);

            Label lblName = new Label();
            lblName.Text = "Name";
            lblName.Location = new Point(20, 70);
            lblName.Size = new Size(100, 25);

            txtName = new TextBox();
            txtName.Location = new Point(130, 67);
            txtName.Size = new Size(220, 27);

            Label lblContact = new Label();
            lblContact.Text = "Contact";
            lblContact.Location = new Point(20, 105);
            lblContact.Size = new Size(100, 25);

            txtContact = new TextBox();
            txtContact.Location = new Point(130, 102);
            txtContact.Size = new Size(220, 27);

            Label lblAddress = new Label();
            lblAddress.Text = "Address";
            lblAddress.Location = new Point(20, 140);
            lblAddress.Size = new Size(100, 25);

            txtAddress = new TextBox();
            txtAddress.Location = new Point(130, 137);
            txtAddress.Size = new Size(220, 27);

            btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Location = new Point(420, 32);
            btnAdd.Size = new Size(100, 30);
            btnAdd.Click += btnAdd_Click;

            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(540, 32);
            btnSave.Size = new Size(100, 30);
            btnSave.Click += btnSave_Click;

            btnEdit = new Button();
            btnEdit.Text = "Edit";
            btnEdit.Location = new Point(420, 75);
            btnEdit.Size = new Size(100, 30);
            btnEdit.Click += btnEdit_Click;

            btnUpdate = new Button();
            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(540, 75);
            btnUpdate.Size = new Size(100, 30);
            btnUpdate.Click += btnUpdate_Click;

            btnDelete = new Button();
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(420, 118);
            btnDelete.Size = new Size(100, 30);
            btnDelete.Click += btnDelete_Click;

            groupBox1.Controls.Add(lblBorrowerID);
            groupBox1.Controls.Add(txtBorrowerID);
            groupBox1.Controls.Add(lblName);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(lblContact);
            groupBox1.Controls.Add(txtContact);
            groupBox1.Controls.Add(lblAddress);
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnDelete);

            GroupBox groupBox2 = new GroupBox();
            groupBox2.Text = "Borrower List";
            groupBox2.Location = new Point(20, 210);
            groupBox2.Size = new Size(740, 280);

            Label lblSearch = new Label();
            lblSearch.Text = "Search";
            lblSearch.Location = new Point(20, 35);
            lblSearch.Size = new Size(80, 25);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(100, 32);
            txtSearch.Size = new Size(600, 27);
            txtSearch.TextChanged += txtSearch_TextChanged;

            grid = new DataGridView();
            grid.Location = new Point(20, 75);
            grid.Size = new Size(700, 185);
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
            borrowersTable = new DataTable();
            borrowersTable.Columns.Add("No.", typeof(int));
            borrowersTable.Columns.Add("Borrower ID", typeof(string));
            borrowersTable.Columns.Add("Name", typeof(string));
            borrowersTable.Columns.Add("Contact", typeof(string));
            borrowersTable.Columns.Add("Address", typeof(string));
        }

        private void LoadBorrowers()
        {
            if (!File.Exists(filePath))
            {
                borrowersTable.Rows.Add(1, "BR001", "Juan Dela Cruz", "09123456789", "Bacolod City");
                borrowersTable.Rows.Add(2, "BR002", "Maria Santos", "09987654321", "Talisay City");

                SaveBorrowers();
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

        private void SaveBorrowers()
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in borrowersTable.Rows)
            {
                sb.AppendLine(
                    row["No."] + "," +
                    row["Borrower ID"] + "," +
                    row["Name"] + "," +
                    row["Contact"] + "," +
                    row["Address"]
                );
            }

            File.WriteAllText(filePath, sb.ToString());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            EnableInputFields();

            txtBorrowerID.ReadOnly = false;

            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            txtBorrowerID.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBorrowerID.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtContact.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            foreach (DataRow row in borrowersTable.Rows)
            {
                if (row["Borrower ID"].ToString() == txtBorrowerID.Text.Trim())
                {
                    MessageBox.Show("Borrower ID already exists.");
                    return;
                }
            }

            borrowersTable.Rows.Add(
                borrowersTable.Rows.Count + 1,
                txtBorrowerID.Text.Trim(),
                txtName.Text.Trim(),
                txtContact.Text.Trim(),
                txtAddress.Text.Trim()
            );

            SaveBorrowers();

            MessageBox.Show("Borrower saved successfully.");

            ClearInputFields();
            DisableInputFields();

            btnSave.Enabled = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0)
            {
                MessageBox.Show("Please select a borrower first.");
                return;
            }

            EnableInputFields();

            txtBorrowerID.ReadOnly = true;

            btnUpdate.Enabled = true;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0)
            {
                MessageBox.Show("Please select a borrower first.");
                return;
            }

            borrowersTable.Rows[selectedRowIndex]["Name"] = txtName.Text.Trim();
            borrowersTable.Rows[selectedRowIndex]["Contact"] = txtContact.Text.Trim();
            borrowersTable.Rows[selectedRowIndex]["Address"] = txtAddress.Text.Trim();

            SaveBorrowers();

            MessageBox.Show("Borrower updated successfully.");

            ClearInputFields();
            DisableInputFields();

            btnUpdate.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;

            selectedRowIndex = -1;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0)
            {
                MessageBox.Show("Please select a borrower first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete this borrower?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                borrowersTable.Rows[selectedRowIndex].Delete();
                borrowersTable.AcceptChanges();

                int number = 1;

                foreach (DataRow row in borrowersTable.Rows)
                {
                    row["No."] = number++;
                }

                SaveBorrowers();

                MessageBox.Show("Borrower deleted successfully.");

                ClearInputFields();
                DisableInputFields();

                btnEdit.Enabled = false;
                btnDelete.Enabled = false;

                selectedRowIndex = -1;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().Replace("'", "''");

            if (string.IsNullOrWhiteSpace(keyword))
            {
                borrowersTable.DefaultView.RowFilter = "";
            }
            else
            {
                borrowersTable.DefaultView.RowFilter =
                    "[Borrower ID] LIKE '%" + keyword + "%' OR " +
                    "[Name] LIKE '%" + keyword + "%' OR " +
                    "[Contact] LIKE '%" + keyword + "%' OR " +
                    "[Address] LIKE '%" + keyword + "%'";
            }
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

            selectedRowIndex = borrowersTable.Rows.IndexOf(selectedView.Row);

            txtBorrowerID.Text = selectedView.Row["Borrower ID"].ToString();
            txtName.Text = selectedView.Row["Name"].ToString();
            txtContact.Text = selectedView.Row["Contact"].ToString();
            txtAddress.Text = selectedView.Row["Address"].ToString();

            EnableInputFields();

            txtBorrowerID.ReadOnly = true;
            txtName.ReadOnly = true;
            txtContact.ReadOnly = true;
            txtAddress.ReadOnly = true;

            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
        }

        private void ApplyStartupAction()
        {
            Text = "Borrower - " + startupAction;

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
                    grid.Focus();
                    break;
            }
        }

        private void ClearInputFields()
        {
            txtBorrowerID.Clear();
            txtName.Clear();
            txtContact.Clear();
            txtAddress.Clear();
        }

        private void EnableInputFields()
        {
            txtBorrowerID.Enabled = true;
            txtName.Enabled = true;
            txtContact.Enabled = true;
            txtAddress.Enabled = true;

            txtBorrowerID.ReadOnly = false;
            txtName.ReadOnly = false;
            txtContact.ReadOnly = false;
            txtAddress.ReadOnly = false;
        }

        private void DisableInputFields()
        {
            txtBorrowerID.Enabled = false;
            txtName.Enabled = false;
            txtContact.Enabled = false;
            txtAddress.Enabled = false;
        }
        private void Borrower_Load(object sender, EventArgs e)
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