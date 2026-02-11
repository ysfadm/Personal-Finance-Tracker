namespace Personal_Finance_Tracker.Forms
{
    partial class AddTransactionForm
    {
        private System.ComponentModel.IContainer components = null;
        private RadioButton rbIncome;
        private RadioButton rbExpense;
        private ComboBox cmbCategory;
        private TextBox txtAmount;
        private DateTimePicker dtpDate;
        private TextBox txtDescription;
        private Button btnSave;
        private Button btnCancel;
        private Label lblType;
        private Label lblCategory;
        private Label lblAmount;
        private Label lblDate;
        private Label lblDescription;
        private GroupBox grpType;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpType = new GroupBox();
            this.rbIncome = new RadioButton();
            this.rbExpense = new RadioButton();
            this.lblType = new Label();
            this.lblCategory = new Label();
            this.cmbCategory = new ComboBox();
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.lblDate = new Label();
            this.dtpDate = new DateTimePicker();
            this.lblDescription = new Label();
            this.txtDescription = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.grpType.SuspendLayout();
            this.SuspendLayout();
            
            // grpType
            this.grpType.Controls.Add(this.rbExpense);
            this.grpType.Controls.Add(this.rbIncome);
            this.grpType.Location = new Point(30, 30);
            this.grpType.Name = "grpType";
            this.grpType.Size = new Size(340, 70);
            this.grpType.TabIndex = 0;
            this.grpType.TabStop = false;
            this.grpType.Text = "Transaction Type";
            
            // rbIncome
            this.rbIncome.AutoSize = true;
            this.rbIncome.Checked = true;
            this.rbIncome.Location = new Point(30, 30);
            this.rbIncome.Name = "rbIncome";
            this.rbIncome.Size = new Size(80, 24);
            this.rbIncome.TabIndex = 0;
            this.rbIncome.TabStop = true;
            this.rbIncome.Text = "Income";
            this.rbIncome.UseVisualStyleBackColor = true;
            this.rbIncome.CheckedChanged += new EventHandler(this.rbIncome_CheckedChanged);
            
            // rbExpense
            this.rbExpense.AutoSize = true;
            this.rbExpense.Location = new Point(180, 30);
            this.rbExpense.Name = "rbExpense";
            this.rbExpense.Size = new Size(85, 24);
            this.rbExpense.TabIndex = 1;
            this.rbExpense.Text = "Expense";
            this.rbExpense.UseVisualStyleBackColor = true;
            this.rbExpense.CheckedChanged += new EventHandler(this.rbExpense_CheckedChanged);
            
            // lblCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new Point(30, 120);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new Size(72, 20);
            this.lblCategory.TabIndex = 1;
            this.lblCategory.Text = "Category:";
            
            // cmbCategory
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new Point(30, 145);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new Size(340, 28);
            this.cmbCategory.TabIndex = 2;
            
            // lblAmount
            this.lblAmount.AutoSize = true;
            this.lblAmount.Location = new Point(30, 190);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new Size(65, 20);
            this.lblAmount.TabIndex = 3;
            this.lblAmount.Text = "Amount:";
            
            // txtAmount
            this.txtAmount.Location = new Point(30, 215);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new Size(340, 27);
            this.txtAmount.TabIndex = 4;
            
            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new Point(30, 260);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new Size(44, 20);
            this.lblDate.TabIndex = 5;
            this.lblDate.Text = "Date:";
            
            // dtpDate
            this.dtpDate.Format = DateTimePickerFormat.Short;
            this.dtpDate.Location = new Point(30, 285);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new Size(340, 27);
            this.dtpDate.TabIndex = 6;
            
            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new Point(30, 330);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new Size(88, 20);
            this.lblDescription.TabIndex = 7;
            this.lblDescription.Text = "Description:";
            
            // txtDescription
            this.txtDescription.Location = new Point(30, 355);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new Size(340, 60);
            this.txtDescription.TabIndex = 8;
            
            // btnSave
            this.btnSave.BackColor = Color.FromArgb(40, 167, 69);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(30, 435);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new Size(160, 40);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new EventHandler(this.btnSave_Click);
            
            // btnCancel
            this.btnCancel.BackColor = Color.FromArgb(220, 53, 69);
            this.btnCancel.FlatStyle = FlatStyle.Flat;
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Location = new Point(210, 435);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new Size(160, 40);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            
            // AddTransactionForm
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(400, 500);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.grpType);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AddTransactionForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Add Transaction";
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
