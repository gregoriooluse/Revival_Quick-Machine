namespace QuickMotorV2
{
    partial class AddValueForm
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
            this.mLblValue = new System.Windows.Forms.Label();
            this.mCmbFilterData = new System.Windows.Forms.ComboBox();
            this.mCmbSpeed = new System.Windows.Forms.ComboBox();
            this.mCmbFilterValue = new System.Windows.Forms.ComboBox();
            this.mLblData = new System.Windows.Forms.Label();
            this.mCmbData = new System.Windows.Forms.ComboBox();
            this.mTableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.mDataGroupBox = new System.Windows.Forms.GroupBox();
            this.mFilterGroupBox = new System.Windows.Forms.GroupBox();
            this.mSpeedGroupBox = new System.Windows.Forms.GroupBox();
            this.mBtnCancel = new System.Windows.Forms.Button();
            this.mBtnView = new System.Windows.Forms.Button();
            this.mTxtValue = new System.Windows.Forms.TextBox();
            this.mTableLayoutPanel1.SuspendLayout();
            this.mDataGroupBox.SuspendLayout();
            this.mFilterGroupBox.SuspendLayout();
            this.mSpeedGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // mLblValue
            // 
            this.mLblValue.AutoSize = true;
            this.mLblValue.Location = new System.Drawing.Point(0, 66);
            this.mLblValue.Name = "mLblValue";
            this.mLblValue.Size = new System.Drawing.Size(48, 13);
            this.mLblValue.TabIndex = 2;
            this.mLblValue.Text = "Operator";
            // 
            // mCmbFilterData
            // 
            this.mCmbFilterData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbFilterData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbFilterData.FormattingEnabled = true;
            this.mCmbFilterData.Location = new System.Drawing.Point(54, 36);
            this.mCmbFilterData.Name = "mCmbFilterData";
            this.mCmbFilterData.Size = new System.Drawing.Size(88, 21);
            this.mCmbFilterData.TabIndex = 3;
            // 
            // mCmbSpeed
            // 
            this.mCmbSpeed.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbSpeed.FormattingEnabled = true;
            this.mCmbSpeed.Items.AddRange(new object[] {
            "Min",
            "Avg",
            "Max",
            "All"});
            this.mCmbSpeed.Location = new System.Drawing.Point(6, 46);
            this.mCmbSpeed.Name = "mCmbSpeed";
            this.mCmbSpeed.Size = new System.Drawing.Size(136, 21);
            this.mCmbSpeed.TabIndex = 0;
            // 
            // mCmbFilterValue
            // 
            this.mCmbFilterValue.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbFilterValue.FormattingEnabled = true;
            this.mCmbFilterValue.Items.AddRange(new object[] {
            "Min",
            "Avg",
            "Max"});
            this.mCmbFilterValue.Location = new System.Drawing.Point(54, 63);
            this.mCmbFilterValue.Name = "mCmbFilterValue";
            this.mCmbFilterValue.Size = new System.Drawing.Size(88, 21);
            this.mCmbFilterValue.TabIndex = 5;
            // 
            // mLblData
            // 
            this.mLblData.AutoSize = true;
            this.mLblData.Location = new System.Drawing.Point(0, 39);
            this.mLblData.Name = "mLblData";
            this.mLblData.Size = new System.Drawing.Size(30, 13);
            this.mLblData.TabIndex = 6;
            this.mLblData.Text = "Data";
            // 
            // mCmbData
            // 
            this.mCmbData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbData.FormattingEnabled = true;
            this.mCmbData.Location = new System.Drawing.Point(6, 46);
            this.mCmbData.Name = "mCmbData";
            this.mCmbData.Size = new System.Drawing.Size(138, 21);
            this.mCmbData.TabIndex = 7;
            // 
            // mTableLayoutPanel1
            // 
            this.mTableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mTableLayoutPanel1.ColumnCount = 5;
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.mTableLayoutPanel1.Controls.Add(this.mDataGroupBox, 4, 0);
            this.mTableLayoutPanel1.Controls.Add(this.mFilterGroupBox, 2, 0);
            this.mTableLayoutPanel1.Controls.Add(this.mSpeedGroupBox, 0, 0);
            this.mTableLayoutPanel1.Location = new System.Drawing.Point(6, 12);
            this.mTableLayoutPanel1.Name = "mTableLayoutPanel1";
            this.mTableLayoutPanel1.RowCount = 1;
            this.mTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mTableLayoutPanel1.Size = new System.Drawing.Size(504, 117);
            this.mTableLayoutPanel1.TabIndex = 2;
            // 
            // mDataGroupBox
            // 
            this.mDataGroupBox.Controls.Add(this.mCmbData);
            this.mDataGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mDataGroupBox.Location = new System.Drawing.Point(351, 3);
            this.mDataGroupBox.Name = "mDataGroupBox";
            this.mDataGroupBox.Size = new System.Drawing.Size(150, 111);
            this.mDataGroupBox.TabIndex = 2;
            this.mDataGroupBox.TabStop = false;
            this.mDataGroupBox.Text = "Display";
            // 
            // mFilterGroupBox
            // 
            this.mFilterGroupBox.Controls.Add(this.mCmbFilterValue);
            this.mFilterGroupBox.Controls.Add(this.mLblValue);
            this.mFilterGroupBox.Controls.Add(this.mCmbFilterData);
            this.mFilterGroupBox.Controls.Add(this.mLblData);
            this.mFilterGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mFilterGroupBox.Location = new System.Drawing.Point(177, 3);
            this.mFilterGroupBox.Name = "mFilterGroupBox";
            this.mFilterGroupBox.Size = new System.Drawing.Size(148, 111);
            this.mFilterGroupBox.TabIndex = 1;
            this.mFilterGroupBox.TabStop = false;
            this.mFilterGroupBox.Text = "Filter";
            // 
            // mSpeedGroupBox
            // 
            this.mSpeedGroupBox.Controls.Add(this.mCmbSpeed);
            this.mSpeedGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mSpeedGroupBox.Enabled = false;
            this.mSpeedGroupBox.Location = new System.Drawing.Point(3, 3);
            this.mSpeedGroupBox.Name = "mSpeedGroupBox";
            this.mSpeedGroupBox.Size = new System.Drawing.Size(148, 111);
            this.mSpeedGroupBox.TabIndex = 0;
            this.mSpeedGroupBox.TabStop = false;
            this.mSpeedGroupBox.Text = "X Axis Data";
            // 
            // mBtnCancel
            // 
            this.mBtnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.mBtnCancel.Location = new System.Drawing.Point(435, 142);
            this.mBtnCancel.Name = "mBtnCancel";
            this.mBtnCancel.Size = new System.Drawing.Size(75, 23);
            this.mBtnCancel.TabIndex = 5;
            this.mBtnCancel.Text = "Close";
            this.mBtnCancel.UseVisualStyleBackColor = true;
            this.mBtnCancel.Click += new System.EventHandler(this.mBtnCancel_Click);
            // 
            // mBtnView
            // 
            this.mBtnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.mBtnView.Location = new System.Drawing.Point(6, 142);
            this.mBtnView.Name = "mBtnView";
            this.mBtnView.Size = new System.Drawing.Size(75, 23);
            this.mBtnView.TabIndex = 3;
            this.mBtnView.Text = "View";
            this.mBtnView.UseVisualStyleBackColor = true;
            this.mBtnView.Click += new System.EventHandler(this._BtnView_Click);
            // 
            // mTxtValue
            // 
            this.mTxtValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.mTxtValue.Location = new System.Drawing.Point(87, 144);
            this.mTxtValue.Name = "mTxtValue";
            this.mTxtValue.Size = new System.Drawing.Size(100, 20);
            this.mTxtValue.TabIndex = 4;
            // 
            // AddValueForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.mBtnCancel;
            this.ClientSize = new System.Drawing.Size(522, 177);
            this.Controls.Add(this.mTxtValue);
            this.Controls.Add(this.mBtnView);
            this.Controls.Add(this.mBtnCancel);
            this.Controls.Add(this.mTableLayoutPanel1);
            this.Name = "AddValueForm";
            this.Text = "Add Value Form";
            this.Load += new System.EventHandler(this.AddValueForm_Load);
            this.mTableLayoutPanel1.ResumeLayout(false);
            this.mDataGroupBox.ResumeLayout(false);
            this.mFilterGroupBox.ResumeLayout(false);
            this.mFilterGroupBox.PerformLayout();
            this.mSpeedGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label mLblValue;
        private System.Windows.Forms.ComboBox mCmbFilterData;
        private System.Windows.Forms.ComboBox mCmbSpeed;
        private System.Windows.Forms.ComboBox mCmbFilterValue;
        private System.Windows.Forms.Label mLblData;
        private System.Windows.Forms.ComboBox mCmbData;
        private System.Windows.Forms.TableLayoutPanel mTableLayoutPanel1;
        private System.Windows.Forms.GroupBox mDataGroupBox;
        private System.Windows.Forms.GroupBox mFilterGroupBox;
        private System.Windows.Forms.GroupBox mSpeedGroupBox;
        private System.Windows.Forms.Button mBtnCancel;
        private System.Windows.Forms.Button mBtnView;
        private System.Windows.Forms.TextBox mTxtValue;
    }
}