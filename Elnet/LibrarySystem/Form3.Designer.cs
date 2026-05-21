namespace LibrarySystem
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnUpdate = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            btnSave = new Button();
            txtAuthor = new TextBox();
            txtTitle = new TextBox();
            txtBookID = new TextBox();
            label3 = new Label();
            btnDelete = new Button();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            groupBox2 = new GroupBox();
            grid1 = new DataGridView();
            txtSearch = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnUpdate);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(txtAuthor);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Controls.Add(txtBookID);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(49, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(540, 158);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Group Detials";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(425, 74);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(306, 75);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(306, 35);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(425, 33);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(96, 117);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(193, 27);
            txtAuthor.TabIndex = 5;
            txtAuthor.TextChanged += txtAuthor_TextChanged;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(96, 76);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(193, 27);
            txtTitle.TabIndex = 4;
            txtTitle.TextChanged += txtTitle_TextChanged;
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(96, 35);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(193, 27);
            txtBookID.TabIndex = 3;
            txtBookID.TextChanged += txtBookID_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 120);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "Author";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(306, 117);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 79);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 1;
            label2.Text = "Title";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 38);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 0;
            label1.Text = "Book ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 48);
            label4.Name = "label4";
            label4.Size = new Size(53, 20);
            label4.TabIndex = 3;
            label4.Text = "Search";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(grid1);
            groupBox2.Controls.Add(txtSearch);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(49, 200);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(540, 317);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // grid1
            // 
            grid1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid1.Location = new Point(86, 93);
            grid1.Name = "grid1";
            grid1.RowHeadersWidth = 51;
            grid1.Size = new Size(431, 205);
            grid1.TabIndex = 10;
            grid1.CellContentClick += grid1_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(86, 45);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(433, 27);
            txtSearch.TabIndex = 9;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 529);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            Load += Form3_Load_1;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grid1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnUpdate;
        private Button btnEdit;
        private Button btnAdd;
        private Button btnSave;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private TextBox txtBookID;
        private Label label3;
        private Button btnDelete;
        private Label label2;
        private Label label1;
        private Label label4;
        private GroupBox groupBox2;
        private DataGridView grid1;
        private TextBox txtSearch;
    }
}