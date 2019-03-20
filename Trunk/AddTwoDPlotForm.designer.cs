namespace QuickMotorV2
{
    partial class AddTwoDPlotForm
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
            this.components = new System.ComponentModel.Container();
            this.mBtnOK = new System.Windows.Forms.Button();
            this.mBtnCancel = new System.Windows.Forms.Button();
            this.mTableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.mXAxisGroupBox = new System.Windows.Forms.GroupBox();
            this.mCmbXOperator = new System.Windows.Forms.ComboBox();
            this.mLblXOperator = new System.Windows.Forms.Label();
            this.mCmbXData = new System.Windows.Forms.ComboBox();
            this.mLblXData = new System.Windows.Forms.Label();
            this.mYAxisGroupBox = new System.Windows.Forms.GroupBox();
            this.mCmbYOperator = new System.Windows.Forms.ComboBox();
            this.mLblOperator = new System.Windows.Forms.Label();
            this.mCmbYData = new System.Windows.Forms.ComboBox();
            this.mLblYData = new System.Windows.Forms.Label();
            this.mBtnView = new System.Windows.Forms.Button();
            this.mTwoDGraphDataGridView = new System.Windows.Forms.DataGridView();
            this.mBtnAdd = new System.Windows.Forms.Button();
            this.mLblColor = new System.Windows.Forms.Label();
            this.mLblLineStyle = new System.Windows.Forms.Label();
            this.mCmbColor = new System.Windows.Forms.ComboBox();
            this.mCmbLineStyle = new System.Windows.Forms.ComboBox();
            this.mGraphStyleGroupBox = new System.Windows.Forms.GroupBox();
            this._contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.mTwoDGraphColorColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.mTwoDGraphLineStyleColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.mTwoDGraphLegendColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.graphDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mTableLayoutPanel1.SuspendLayout();
            this.mXAxisGroupBox.SuspendLayout();
            this.mYAxisGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mTwoDGraphDataGridView)).BeginInit();
            this.mGraphStyleGroupBox.SuspendLayout();
            this._contextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // mBtnOK
            // 
            this.mBtnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.mBtnOK.Location = new System.Drawing.Point(495, 321);
            this.mBtnOK.Name = "mBtnOK";
            this.mBtnOK.Size = new System.Drawing.Size(75, 23);
            this.mBtnOK.TabIndex = 4;
            this.mBtnOK.Text = "OK";
            this.mBtnOK.UseVisualStyleBackColor = true;
            this.mBtnOK.Click += new System.EventHandler(this._BtnOK_Click);
            // 
            // mBtnCancel
            // 
            this.mBtnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.mBtnCancel.Location = new System.Drawing.Point(414, 321);
            this.mBtnCancel.Name = "mBtnCancel";
            this.mBtnCancel.Size = new System.Drawing.Size(75, 23);
            this.mBtnCancel.TabIndex = 3;
            this.mBtnCancel.Text = "Cancel";
            this.mBtnCancel.UseVisualStyleBackColor = true;
            // 
            // mTableLayoutPanel1
            // 
            this.mTableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mTableLayoutPanel1.ColumnCount = 2;
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mTableLayoutPanel1.Controls.Add(this.mXAxisGroupBox, 0, 0);
            this.mTableLayoutPanel1.Controls.Add(this.mYAxisGroupBox, 1, 0);
            this.mTableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.mTableLayoutPanel1.Name = "mTableLayoutPanel1";
            this.mTableLayoutPanel1.RowCount = 1;
            this.mTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mTableLayoutPanel1.Size = new System.Drawing.Size(558, 100);
            this.mTableLayoutPanel1.TabIndex = 1;
            // 
            // mXAxisGroupBox
            // 
            this.mXAxisGroupBox.Controls.Add(this.mCmbXOperator);
            this.mXAxisGroupBox.Controls.Add(this.mLblXOperator);
            this.mXAxisGroupBox.Controls.Add(this.mCmbXData);
            this.mXAxisGroupBox.Controls.Add(this.mLblXData);
            this.mXAxisGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mXAxisGroupBox.Location = new System.Drawing.Point(3, 3);
            this.mXAxisGroupBox.Name = "mXAxisGroupBox";
            this.mXAxisGroupBox.Size = new System.Drawing.Size(273, 94);
            this.mXAxisGroupBox.TabIndex = 0;
            this.mXAxisGroupBox.TabStop = false;
            this.mXAxisGroupBox.Text = "X Axis";
            // 
            // mCmbXOperator
            // 
            this.mCmbXOperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbXOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbXOperator.FormattingEnabled = true;
            this.mCmbXOperator.Items.AddRange(new object[] {
            "No Opp",
            "Max",
            "Min",
            "Avg"});
            this.mCmbXOperator.Location = new System.Drawing.Point(60, 64);
            this.mCmbXOperator.Name = "mCmbXOperator";
            this.mCmbXOperator.Size = new System.Drawing.Size(207, 21);
            this.mCmbXOperator.TabIndex = 5;
            // 
            // mLblXOperator
            // 
            this.mLblXOperator.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.mLblXOperator.AutoSize = true;
            this.mLblXOperator.Location = new System.Drawing.Point(6, 67);
            this.mLblXOperator.Name = "mLblXOperator";
            this.mLblXOperator.Size = new System.Drawing.Size(48, 13);
            this.mLblXOperator.TabIndex = 4;
            this.mLblXOperator.Text = "Operator";
            // 
            // mCmbXData
            // 
            this.mCmbXData.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbXData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbXData.FormattingEnabled = true;
            this.mCmbXData.Location = new System.Drawing.Point(42, 28);
            this.mCmbXData.Name = "mCmbXData";
            this.mCmbXData.Size = new System.Drawing.Size(225, 21);
            this.mCmbXData.TabIndex = 0;
            // 
            // mLblXData
            // 
            this.mLblXData.AutoSize = true;
            this.mLblXData.Location = new System.Drawing.Point(6, 31);
            this.mLblXData.Name = "mLblXData";
            this.mLblXData.Size = new System.Drawing.Size(30, 13);
            this.mLblXData.TabIndex = 0;
            this.mLblXData.Text = "Data";
            // 
            // mYAxisGroupBox
            // 
            this.mYAxisGroupBox.Controls.Add(this.mCmbYOperator);
            this.mYAxisGroupBox.Controls.Add(this.mLblOperator);
            this.mYAxisGroupBox.Controls.Add(this.mCmbYData);
            this.mYAxisGroupBox.Controls.Add(this.mLblYData);
            this.mYAxisGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mYAxisGroupBox.Location = new System.Drawing.Point(282, 3);
            this.mYAxisGroupBox.Name = "mYAxisGroupBox";
            this.mYAxisGroupBox.Size = new System.Drawing.Size(273, 94);
            this.mYAxisGroupBox.TabIndex = 1;
            this.mYAxisGroupBox.TabStop = false;
            this.mYAxisGroupBox.Text = "Y Axis";
            // 
            // mCmbYOperator
            // 
            this.mCmbYOperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbYOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbYOperator.FormattingEnabled = true;
            this.mCmbYOperator.Items.AddRange(new object[] {
            "No Opp",
            "Max",
            "Min",
            "Avg",
            "At Point X"});
            this.mCmbYOperator.Location = new System.Drawing.Point(60, 64);
            this.mCmbYOperator.Name = "mCmbYOperator";
            this.mCmbYOperator.Size = new System.Drawing.Size(207, 21);
            this.mCmbYOperator.TabIndex = 3;
            // 
            // mLblOperator
            // 
            this.mLblOperator.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.mLblOperator.AutoSize = true;
            this.mLblOperator.Location = new System.Drawing.Point(6, 67);
            this.mLblOperator.Name = "mLblOperator";
            this.mLblOperator.Size = new System.Drawing.Size(48, 13);
            this.mLblOperator.TabIndex = 2;
            this.mLblOperator.Text = "Operator";
            // 
            // mCmbYData
            // 
            this.mCmbYData.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbYData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbYData.FormattingEnabled = true;
            this.mCmbYData.Location = new System.Drawing.Point(42, 28);
            this.mCmbYData.Name = "mCmbYData";
            this.mCmbYData.Size = new System.Drawing.Size(225, 21);
            this.mCmbYData.TabIndex = 1;
            // 
            // mLblYData
            // 
            this.mLblYData.AutoSize = true;
            this.mLblYData.Location = new System.Drawing.Point(6, 31);
            this.mLblYData.Name = "mLblYData";
            this.mLblYData.Size = new System.Drawing.Size(30, 13);
            this.mLblYData.TabIndex = 0;
            this.mLblYData.Text = "Data";
            // 
            // mBtnView
            // 
            this.mBtnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.mBtnView.Location = new System.Drawing.Point(12, 321);
            this.mBtnView.Name = "mBtnView";
            this.mBtnView.Size = new System.Drawing.Size(75, 23);
            this.mBtnView.TabIndex = 2;
            this.mBtnView.Text = "View";
            this.mBtnView.UseVisualStyleBackColor = true;
            this.mBtnView.Click += new System.EventHandler(this._BtnView_Click);
            // 
            // mTwoDGraphDataGridView
            // 
            this.mTwoDGraphDataGridView.AllowUserToAddRows = false;
            this.mTwoDGraphDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mTwoDGraphDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.mTwoDGraphDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mTwoDGraphColorColumn,
            this.mTwoDGraphLineStyleColumn,
            this.mTwoDGraphLegendColumn,
            this.graphDataGridViewColumn});
            this.mTwoDGraphDataGridView.ContextMenuStrip = this._contextMenu;
            this.mTwoDGraphDataGridView.Location = new System.Drawing.Point(12, 118);
            this.mTwoDGraphDataGridView.Name = "mTwoDGraphDataGridView";
            this.mTwoDGraphDataGridView.Size = new System.Drawing.Size(407, 197);
            this.mTwoDGraphDataGridView.TabIndex = 5;
            this.mTwoDGraphDataGridView.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.mTwoDGraphDataGridView_CellEndEdit);
            // 
            // mBtnAdd
            // 
            this.mBtnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnAdd.Location = new System.Drawing.Point(61, 73);
            this.mBtnAdd.Name = "mBtnAdd";
            this.mBtnAdd.Size = new System.Drawing.Size(75, 23);
            this.mBtnAdd.TabIndex = 10;
            this.mBtnAdd.Text = "Add Graph";
            this.mBtnAdd.UseVisualStyleBackColor = true;
            this.mBtnAdd.Click += new System.EventHandler(this.mBtnAdd_Click);
            // 
            // mLblColor
            // 
            this.mLblColor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mLblColor.AutoSize = true;
            this.mLblColor.Location = new System.Drawing.Point(5, 22);
            this.mLblColor.Name = "mLblColor";
            this.mLblColor.Size = new System.Drawing.Size(31, 13);
            this.mLblColor.TabIndex = 11;
            this.mLblColor.Text = "Color";
            // 
            // mLblLineStyle
            // 
            this.mLblLineStyle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mLblLineStyle.AutoSize = true;
            this.mLblLineStyle.Location = new System.Drawing.Point(5, 49);
            this.mLblLineStyle.Name = "mLblLineStyle";
            this.mLblLineStyle.Size = new System.Drawing.Size(53, 13);
            this.mLblLineStyle.TabIndex = 12;
            this.mLblLineStyle.Text = "Line Style";
            // 
            // mCmbColor
            // 
            this.mCmbColor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbColor.FormattingEnabled = true;
            this.mCmbColor.Items.AddRange(new object[] {
            "cyan",
            "magenta",
            "yellow",
            "red",
            "green",
            "blue",
            "white",
            "black"});
            this.mCmbColor.Location = new System.Drawing.Point(42, 19);
            this.mCmbColor.Name = "mCmbColor";
            this.mCmbColor.Size = new System.Drawing.Size(94, 21);
            this.mCmbColor.TabIndex = 13;
            // 
            // mCmbLineStyle
            // 
            this.mCmbLineStyle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbLineStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbLineStyle.FormattingEnabled = true;
            this.mCmbLineStyle.Items.AddRange(new object[] {
            "solid",
            "dashed",
            "dotted",
            "dash-dot"});
            this.mCmbLineStyle.Location = new System.Drawing.Point(64, 46);
            this.mCmbLineStyle.Name = "mCmbLineStyle";
            this.mCmbLineStyle.Size = new System.Drawing.Size(72, 21);
            this.mCmbLineStyle.TabIndex = 14;
            this.mCmbLineStyle.TabStop = false;
            // 
            // mGraphStyleGroupBox
            // 
            this.mGraphStyleGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.mGraphStyleGroupBox.Controls.Add(this.mLblColor);
            this.mGraphStyleGroupBox.Controls.Add(this.mBtnAdd);
            this.mGraphStyleGroupBox.Controls.Add(this.mLblLineStyle);
            this.mGraphStyleGroupBox.Controls.Add(this.mCmbLineStyle);
            this.mGraphStyleGroupBox.Controls.Add(this.mCmbColor);
            this.mGraphStyleGroupBox.Location = new System.Drawing.Point(425, 118);
            this.mGraphStyleGroupBox.Name = "mGraphStyleGroupBox";
            this.mGraphStyleGroupBox.Size = new System.Drawing.Size(145, 104);
            this.mGraphStyleGroupBox.TabIndex = 15;
            this.mGraphStyleGroupBox.TabStop = false;
            this.mGraphStyleGroupBox.Text = "Graph Style";
            // 
            // _contextMenu
            // 
            this._contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this._contextMenu.Name = "_contextMenu";
            this._contextMenu.Size = new System.Drawing.Size(108, 26);
            this._contextMenu.Click += new System.EventHandler(this._contextMenu_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(152, 22);
            this.toolStripMenuItem1.Text = "Delete";
            // 
            // mTwoDGraphColorColumn
            // 
            this.mTwoDGraphColorColumn.HeaderText = "Color";
            this.mTwoDGraphColorColumn.Items.AddRange(new object[] {
            "cyan",
            "magenta",
            "yellow",
            "red",
            "green",
            "blue",
            "white",
            "black"});
            this.mTwoDGraphColorColumn.Name = "mTwoDGraphColorColumn";
            this.mTwoDGraphColorColumn.Width = 80;
            // 
            // mTwoDGraphLineStyleColumn
            // 
            this.mTwoDGraphLineStyleColumn.HeaderText = "Line Style";
            this.mTwoDGraphLineStyleColumn.Items.AddRange(new object[] {
            "solid",
            "dashed",
            "dotted",
            "dash-dot"});
            this.mTwoDGraphLineStyleColumn.Name = "mTwoDGraphLineStyleColumn";
            this.mTwoDGraphLineStyleColumn.Width = 80;
            // 
            // mTwoDGraphLegendColumn
            // 
            this.mTwoDGraphLegendColumn.HeaderText = "Legend";
            this.mTwoDGraphLegendColumn.Name = "mTwoDGraphLegendColumn";
            this.mTwoDGraphLegendColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.mTwoDGraphLegendColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.mTwoDGraphLegendColumn.Width = 200;
            // 
            // graphDataGridViewColumn
            // 
            this.graphDataGridViewColumn.HeaderText = "";
            this.graphDataGridViewColumn.Name = "graphDataGridViewColumn";
            this.graphDataGridViewColumn.Visible = false;
            // 
            // AddTwoDPlotForm
            // 
            this.AcceptButton = this.mBtnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.mBtnCancel;
            this.ClientSize = new System.Drawing.Size(582, 356);
            this.Controls.Add(this.mGraphStyleGroupBox);
            this.Controls.Add(this.mTwoDGraphDataGridView);
            this.Controls.Add(this.mBtnView);
            this.Controls.Add(this.mTableLayoutPanel1);
            this.Controls.Add(this.mBtnCancel);
            this.Controls.Add(this.mBtnOK);
            this.Name = "AddTwoDPlotForm";
            this.Text = "Add 2D Graph";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this._AddTwoDGraphForm_FormClosing);
            this.mTableLayoutPanel1.ResumeLayout(false);
            this.mXAxisGroupBox.ResumeLayout(false);
            this.mXAxisGroupBox.PerformLayout();
            this.mYAxisGroupBox.ResumeLayout(false);
            this.mYAxisGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mTwoDGraphDataGridView)).EndInit();
            this.mGraphStyleGroupBox.ResumeLayout(false);
            this.mGraphStyleGroupBox.PerformLayout();
            this._contextMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button mBtnOK;
        private System.Windows.Forms.Button mBtnCancel;
        private System.Windows.Forms.TableLayoutPanel mTableLayoutPanel1;
        private System.Windows.Forms.GroupBox mXAxisGroupBox;
        private System.Windows.Forms.ComboBox mCmbXData;
        private System.Windows.Forms.Label mLblXData;
        private System.Windows.Forms.GroupBox mYAxisGroupBox;
        private System.Windows.Forms.ComboBox mCmbYOperator;
        private System.Windows.Forms.Label mLblOperator;
        private System.Windows.Forms.ComboBox mCmbYData;
        private System.Windows.Forms.Label mLblYData;
        private System.Windows.Forms.Button mBtnView;
        private System.Windows.Forms.ComboBox mCmbXOperator;
        private System.Windows.Forms.Label mLblXOperator;
        private System.Windows.Forms.DataGridView mTwoDGraphDataGridView;
        private System.Windows.Forms.Button mBtnAdd;
        private System.Windows.Forms.Label mLblColor;
        private System.Windows.Forms.Label mLblLineStyle;
        private System.Windows.Forms.ComboBox mCmbColor;
        private System.Windows.Forms.ComboBox mCmbLineStyle;
        private System.Windows.Forms.GroupBox mGraphStyleGroupBox;
        private System.Windows.Forms.ContextMenuStrip _contextMenu;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.DataGridViewComboBoxColumn mTwoDGraphColorColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn mTwoDGraphLineStyleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mTwoDGraphLegendColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn graphDataGridViewColumn;
    }
}