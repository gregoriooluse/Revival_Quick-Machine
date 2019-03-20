namespace QuickMotorV2
{
    partial class AddThreeDPlotForm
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
            this.mTableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.mXAxisGroupBox = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this._cmbXData = new System.Windows.Forms.ComboBox();
            this.mLblXData = new System.Windows.Forms.Label();
            this.mYAxisGroupBox = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this._cmbYData = new System.Windows.Forms.ComboBox();
            this.mLblYData = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.mLblFilter = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this._twoDFilterCount = new System.Windows.Forms.DomainUpDown();
            this._filterCount = new System.Windows.Forms.DomainUpDown();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this._interpRefinement = new System.Windows.Forms.TrackBar();
            this._rbtnInterpData = new System.Windows.Forms.RadioButton();
            this.Scale = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this._txtMaxScale = new System.Windows.Forms.TextBox();
            this._rbtnAutoScale = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this._rbtnManScale = new System.Windows.Forms.RadioButton();
            this._txtMinScale = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.mZAxisGroupBox = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel11 = new System.Windows.Forms.TableLayoutPanel();
            this._cmbZData = new System.Windows.Forms.ComboBox();
            this.mLblZAxis = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.mContourGroupBox = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this._rbtnManualLabel = new System.Windows.Forms.RadioButton();
            this._btnContourAdd = new System.Windows.Forms.Button();
            this._rbtnContourLabels = new System.Windows.Forms.RadioButton();
            this._txtContourAdd = new System.Windows.Forms.TextBox();
            this._contourListBox = new System.Windows.Forms.ListBox();
            this.mContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel12 = new System.Windows.Forms.TableLayoutPanel();
            this._rbtnSfPlot = new System.Windows.Forms.RadioButton();
            this._rbtnCtPlot = new System.Windows.Forms.RadioButton();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnView = new System.Windows.Forms.Button();
            this.mTableLayoutPanel1.SuspendLayout();
            this.mXAxisGroupBox.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.mYAxisGroupBox.SuspendLayout();
            this.tableLayoutPanel10.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._interpRefinement)).BeginInit();
            this.Scale.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.mZAxisGroupBox.SuspendLayout();
            this.tableLayoutPanel11.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.mContourGroupBox.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            this.mContextMenu.SuspendLayout();
            this.tableLayoutPanel12.SuspendLayout();
            this.SuspendLayout();
            // 
            // mTableLayoutPanel1
            // 
            this.mTableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mTableLayoutPanel1.ColumnCount = 2;
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mTableLayoutPanel1.Controls.Add(this.mXAxisGroupBox, 0, 0);
            this.mTableLayoutPanel1.Controls.Add(this.mYAxisGroupBox, 1, 0);
            this.mTableLayoutPanel1.Controls.Add(this.tableLayoutPanel1, 0, 1);
            this.mTableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 1);
            this.mTableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.mTableLayoutPanel1.Name = "mTableLayoutPanel1";
            this.mTableLayoutPanel1.RowCount = 2;
            this.mTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.mTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mTableLayoutPanel1.Size = new System.Drawing.Size(661, 323);
            this.mTableLayoutPanel1.TabIndex = 2;
            // 
            // mXAxisGroupBox
            // 
            this.mXAxisGroupBox.Controls.Add(this.tableLayoutPanel9);
            this.mXAxisGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mXAxisGroupBox.Location = new System.Drawing.Point(3, 3);
            this.mXAxisGroupBox.Name = "mXAxisGroupBox";
            this.mXAxisGroupBox.Size = new System.Drawing.Size(324, 62);
            this.mXAxisGroupBox.TabIndex = 0;
            this.mXAxisGroupBox.TabStop = false;
            this.mXAxisGroupBox.Text = "X Axis";
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.ColumnCount = 2;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.Controls.Add(this._cmbXData, 1, 0);
            this.tableLayoutPanel9.Controls.Add(this.mLblXData, 0, 0);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 1;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(318, 43);
            this.tableLayoutPanel9.TabIndex = 11;
            // 
            // _cmbXData
            // 
            this._cmbXData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbXData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbXData.FormattingEnabled = true;
            this._cmbXData.Location = new System.Drawing.Point(43, 11);
            this._cmbXData.Name = "_cmbXData";
            this._cmbXData.Size = new System.Drawing.Size(272, 21);
            this._cmbXData.TabIndex = 2;
            // 
            // mLblXData
            // 
            this.mLblXData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.mLblXData.AutoSize = true;
            this.mLblXData.Location = new System.Drawing.Point(3, 15);
            this.mLblXData.Name = "mLblXData";
            this.mLblXData.Size = new System.Drawing.Size(34, 13);
            this.mLblXData.TabIndex = 0;
            this.mLblXData.Text = "Data";
            // 
            // mYAxisGroupBox
            // 
            this.mYAxisGroupBox.Controls.Add(this.tableLayoutPanel10);
            this.mYAxisGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mYAxisGroupBox.Location = new System.Drawing.Point(333, 3);
            this.mYAxisGroupBox.Name = "mYAxisGroupBox";
            this.mYAxisGroupBox.Size = new System.Drawing.Size(325, 62);
            this.mYAxisGroupBox.TabIndex = 2;
            this.mYAxisGroupBox.TabStop = false;
            this.mYAxisGroupBox.Text = "Y Axis";
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.ColumnCount = 2;
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Controls.Add(this._cmbYData, 1, 0);
            this.tableLayoutPanel10.Controls.Add(this.mLblYData, 0, 0);
            this.tableLayoutPanel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel10.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.RowCount = 1;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.Size = new System.Drawing.Size(319, 43);
            this.tableLayoutPanel10.TabIndex = 11;
            // 
            // _cmbYData
            // 
            this._cmbYData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbYData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbYData.FormattingEnabled = true;
            this._cmbYData.Location = new System.Drawing.Point(43, 11);
            this._cmbYData.Name = "_cmbYData";
            this._cmbYData.Size = new System.Drawing.Size(273, 21);
            this._cmbYData.TabIndex = 1;
            // 
            // mLblYData
            // 
            this.mLblYData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.mLblYData.AutoSize = true;
            this.mLblYData.Location = new System.Drawing.Point(3, 15);
            this.mLblYData.Name = "mLblYData";
            this.mLblYData.Size = new System.Drawing.Size(34, 13);
            this.mLblYData.TabIndex = 0;
            this.mLblYData.Text = "Data";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.mZAxisGroupBox, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 71);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(324, 249);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel3);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 77);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(318, 169);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Gaussian Blur";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel5, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.Scale, 0, 2);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38.72752F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 29.32227F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 31.95021F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(312, 150);
            this.tableLayoutPanel3.TabIndex = 11;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 49.18033F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.81967F));
            this.tableLayoutPanel4.Controls.Add(this.mLblFilter, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this._twoDFilterCount, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this._filterCount, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56.41026F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43.58974F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(306, 52);
            this.tableLayoutPanel4.TabIndex = 12;
            // 
            // mLblFilter
            // 
            this.mLblFilter.AutoSize = true;
            this.mLblFilter.Location = new System.Drawing.Point(3, 0);
            this.mLblFilter.Name = "mLblFilter";
            this.mLblFilter.Size = new System.Drawing.Size(125, 13);
            this.mLblFilter.TabIndex = 4;
            this.mLblFilter.Text = "1D (Number of Iterations)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "2D (Number of Iterations)";
            // 
            // _twoDFilterCount
            // 
            this._twoDFilterCount.Items.Add("15");
            this._twoDFilterCount.Items.Add("14");
            this._twoDFilterCount.Items.Add("13");
            this._twoDFilterCount.Items.Add("12");
            this._twoDFilterCount.Items.Add("11");
            this._twoDFilterCount.Items.Add("10");
            this._twoDFilterCount.Items.Add("9");
            this._twoDFilterCount.Items.Add("8");
            this._twoDFilterCount.Items.Add("7");
            this._twoDFilterCount.Items.Add("6");
            this._twoDFilterCount.Items.Add("5");
            this._twoDFilterCount.Items.Add("4");
            this._twoDFilterCount.Items.Add("3");
            this._twoDFilterCount.Items.Add("2");
            this._twoDFilterCount.Items.Add("1");
            this._twoDFilterCount.Items.Add("0");
            this._twoDFilterCount.Location = new System.Drawing.Point(153, 32);
            this._twoDFilterCount.Name = "_twoDFilterCount";
            this._twoDFilterCount.Size = new System.Drawing.Size(51, 20);
            this._twoDFilterCount.TabIndex = 6;
            this._twoDFilterCount.SelectedItemChanged += new System.EventHandler(this.m2DFilterCount_SelectedItemChanged);
            // 
            // _filterCount
            // 
            this._filterCount.Items.Add("15");
            this._filterCount.Items.Add("14");
            this._filterCount.Items.Add("13");
            this._filterCount.Items.Add("12");
            this._filterCount.Items.Add("11");
            this._filterCount.Items.Add("10");
            this._filterCount.Items.Add("9");
            this._filterCount.Items.Add("8");
            this._filterCount.Items.Add("7");
            this._filterCount.Items.Add("6");
            this._filterCount.Items.Add("5");
            this._filterCount.Items.Add("4");
            this._filterCount.Items.Add("3");
            this._filterCount.Items.Add("2");
            this._filterCount.Items.Add("1");
            this._filterCount.Items.Add("0");
            this._filterCount.Location = new System.Drawing.Point(153, 3);
            this._filterCount.Name = "_filterCount";
            this._filterCount.Size = new System.Drawing.Size(51, 20);
            this._filterCount.TabIndex = 3;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.06557F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63.93443F));
            this.tableLayoutPanel5.Controls.Add(this._interpRefinement, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this._rbtnInterpData, 0, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 61);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(306, 37);
            this.tableLayoutPanel5.TabIndex = 13;
            // 
            // _interpRefinement
            // 
            this._interpRefinement.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._interpRefinement.Location = new System.Drawing.Point(113, 3);
            this._interpRefinement.Maximum = 1000;
            this._interpRefinement.Minimum = 10;
            this._interpRefinement.Name = "_interpRefinement";
            this._interpRefinement.Size = new System.Drawing.Size(190, 31);
            this._interpRefinement.TabIndex = 8;
            this._interpRefinement.TickStyle = System.Windows.Forms.TickStyle.None;
            this._interpRefinement.Value = 500;
            // 
            // _rbtnInterpData
            // 
            this._rbtnInterpData.AutoCheck = false;
            this._rbtnInterpData.AutoSize = true;
            this._rbtnInterpData.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rbtnInterpData.Location = new System.Drawing.Point(3, 3);
            this._rbtnInterpData.Name = "_rbtnInterpData";
            this._rbtnInterpData.Size = new System.Drawing.Size(104, 31);
            this._rbtnInterpData.TabIndex = 9;
            this._rbtnInterpData.TabStop = true;
            this._rbtnInterpData.Text = "Interpolate Data";
            this._rbtnInterpData.UseVisualStyleBackColor = true;
            this._rbtnInterpData.Click += new System.EventHandler(this.mRBtnInterpData_Click);
            // 
            // Scale
            // 
            this.Scale.Controls.Add(this.tableLayoutPanel7);
            this.Scale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Scale.Location = new System.Drawing.Point(3, 104);
            this.Scale.Name = "Scale";
            this.Scale.Size = new System.Drawing.Size(306, 43);
            this.Scale.TabIndex = 10;
            this.Scale.TabStop = false;
            this.Scale.Text = "Scale";
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 6;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableLayoutPanel7.Controls.Add(this._txtMaxScale, 5, 0);
            this.tableLayoutPanel7.Controls.Add(this._rbtnAutoScale, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.label3, 4, 0);
            this.tableLayoutPanel7.Controls.Add(this._rbtnManScale, 1, 0);
            this.tableLayoutPanel7.Controls.Add(this._txtMinScale, 3, 0);
            this.tableLayoutPanel7.Controls.Add(this.label2, 2, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(300, 24);
            this.tableLayoutPanel7.TabIndex = 11;
            // 
            // _txtMaxScale
            // 
            this._txtMaxScale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMaxScale.Enabled = false;
            this._txtMaxScale.Location = new System.Drawing.Point(261, 3);
            this._txtMaxScale.Name = "_txtMaxScale";
            this._txtMaxScale.Size = new System.Drawing.Size(36, 20);
            this._txtMaxScale.TabIndex = 5;
            this._txtMaxScale.Text = "100";
            // 
            // _rbtnAutoScale
            // 
            this._rbtnAutoScale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._rbtnAutoScale.AutoSize = true;
            this._rbtnAutoScale.Checked = true;
            this._rbtnAutoScale.Location = new System.Drawing.Point(3, 3);
            this._rbtnAutoScale.Name = "_rbtnAutoScale";
            this._rbtnAutoScale.Size = new System.Drawing.Size(63, 17);
            this._rbtnAutoScale.TabIndex = 0;
            this._rbtnAutoScale.TabStop = true;
            this._rbtnAutoScale.Text = "Auto";
            this._rbtnAutoScale.UseVisualStyleBackColor = true;
            this._rbtnAutoScale.CheckedChanged += new System.EventHandler(this.mRbtnAutoScale_Changed);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Enabled = false;
            this.label3.Location = new System.Drawing.Point(221, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Max";
            // 
            // _rbtnManScale
            // 
            this._rbtnManScale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._rbtnManScale.AutoSize = true;
            this._rbtnManScale.Location = new System.Drawing.Point(72, 3);
            this._rbtnManScale.Name = "_rbtnManScale";
            this._rbtnManScale.Size = new System.Drawing.Size(63, 17);
            this._rbtnManScale.TabIndex = 1;
            this._rbtnManScale.Text = "Manual";
            this._rbtnManScale.UseVisualStyleBackColor = true;
            this._rbtnManScale.CheckedChanged += new System.EventHandler(this.mRbtnManScale_Changed);
            // 
            // _txtMinScale
            // 
            this._txtMinScale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMinScale.Enabled = false;
            this._txtMinScale.Location = new System.Drawing.Point(181, 3);
            this._txtMinScale.Name = "_txtMinScale";
            this._txtMinScale.Size = new System.Drawing.Size(34, 20);
            this._txtMinScale.TabIndex = 3;
            this._txtMinScale.Text = "0";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Enabled = false;
            this.label2.Location = new System.Drawing.Point(141, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Min";
            // 
            // mZAxisGroupBox
            // 
            this.mZAxisGroupBox.Controls.Add(this.tableLayoutPanel11);
            this.mZAxisGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mZAxisGroupBox.Location = new System.Drawing.Point(3, 3);
            this.mZAxisGroupBox.Name = "mZAxisGroupBox";
            this.mZAxisGroupBox.Size = new System.Drawing.Size(318, 68);
            this.mZAxisGroupBox.TabIndex = 1;
            this.mZAxisGroupBox.TabStop = false;
            this.mZAxisGroupBox.Text = "Z Axis";
            // 
            // tableLayoutPanel11
            // 
            this.tableLayoutPanel11.ColumnCount = 2;
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel11.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel11.Controls.Add(this._cmbZData, 1, 0);
            this.tableLayoutPanel11.Controls.Add(this.mLblZAxis, 0, 0);
            this.tableLayoutPanel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel11.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel11.Name = "tableLayoutPanel11";
            this.tableLayoutPanel11.RowCount = 1;
            this.tableLayoutPanel11.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel11.Size = new System.Drawing.Size(312, 49);
            this.tableLayoutPanel11.TabIndex = 11;
            // 
            // _cmbZData
            // 
            this._cmbZData.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbZData.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbZData.FormattingEnabled = true;
            this._cmbZData.Location = new System.Drawing.Point(43, 14);
            this._cmbZData.Name = "_cmbZData";
            this._cmbZData.Size = new System.Drawing.Size(266, 21);
            this._cmbZData.TabIndex = 2;
            // 
            // mLblZAxis
            // 
            this.mLblZAxis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.mLblZAxis.AutoSize = true;
            this.mLblZAxis.Location = new System.Drawing.Point(3, 18);
            this.mLblZAxis.Name = "mLblZAxis";
            this.mLblZAxis.Size = new System.Drawing.Size(34, 13);
            this.mLblZAxis.TabIndex = 0;
            this.mLblZAxis.Text = "Data";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.mContourGroupBox, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel12, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(333, 71);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.Size = new System.Drawing.Size(325, 249);
            this.tableLayoutPanel2.TabIndex = 5;
            // 
            // mContourGroupBox
            // 
            this.mContourGroupBox.Controls.Add(this.tableLayoutPanel8);
            this.mContourGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mContourGroupBox.Enabled = false;
            this.mContourGroupBox.Location = new System.Drawing.Point(3, 33);
            this.mContourGroupBox.Name = "mContourGroupBox";
            this.mContourGroupBox.Size = new System.Drawing.Size(319, 213);
            this.mContourGroupBox.TabIndex = 2;
            this.mContourGroupBox.TabStop = false;
            this.mContourGroupBox.Text = "Contours";
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.ColumnCount = 2;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 85F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel8.Controls.Add(this._rbtnManualLabel, 1, 3);
            this.tableLayoutPanel8.Controls.Add(this._btnContourAdd, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this._rbtnContourLabels, 1, 2);
            this.tableLayoutPanel8.Controls.Add(this._txtContourAdd, 1, 0);
            this.tableLayoutPanel8.Controls.Add(this._contourListBox, 1, 1);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 4;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(313, 194);
            this.tableLayoutPanel8.TabIndex = 11;
            // 
            // _rbtnManualLabel
            // 
            this._rbtnManualLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._rbtnManualLabel.AutoSize = true;
            this._rbtnManualLabel.Location = new System.Drawing.Point(88, 174);
            this._rbtnManualLabel.Name = "_rbtnManualLabel";
            this._rbtnManualLabel.Size = new System.Drawing.Size(134, 17);
            this._rbtnManualLabel.TabIndex = 4;
            this._rbtnManualLabel.Text = "Manual Contour Labels";
            this._rbtnManualLabel.UseVisualStyleBackColor = true;
            // 
            // _btnContourAdd
            // 
            this._btnContourAdd.Location = new System.Drawing.Point(3, 3);
            this._btnContourAdd.Name = "_btnContourAdd";
            this._btnContourAdd.Size = new System.Drawing.Size(75, 19);
            this._btnContourAdd.TabIndex = 1;
            this._btnContourAdd.Text = "Add";
            this._btnContourAdd.UseVisualStyleBackColor = true;
            this._btnContourAdd.Click += new System.EventHandler(this._BtnContourAdd_Click);
            // 
            // _rbtnContourLabels
            // 
            this._rbtnContourLabels.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._rbtnContourLabels.AutoSize = true;
            this._rbtnContourLabels.Checked = true;
            this._rbtnContourLabels.Location = new System.Drawing.Point(88, 149);
            this._rbtnContourLabels.Name = "_rbtnContourLabels";
            this._rbtnContourLabels.Size = new System.Drawing.Size(121, 17);
            this._rbtnContourLabels.TabIndex = 3;
            this._rbtnContourLabels.TabStop = true;
            this._rbtnContourLabels.Text = "Auto Contour Labels";
            this._rbtnContourLabels.UseVisualStyleBackColor = true;
            // 
            // _txtContourAdd
            // 
            this._txtContourAdd.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._txtContourAdd.Location = new System.Drawing.Point(88, 3);
            this._txtContourAdd.Name = "_txtContourAdd";
            this._txtContourAdd.Size = new System.Drawing.Size(222, 20);
            this._txtContourAdd.TabIndex = 0;
            this._txtContourAdd.KeyUp += new System.Windows.Forms.KeyEventHandler(this.mTxtContourAdd_KeyUp);
            // 
            // _contourListBox
            // 
            this._contourListBox.ContextMenuStrip = this.mContextMenu;
            this._contourListBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._contourListBox.FormattingEnabled = true;
            this._contourListBox.Location = new System.Drawing.Point(88, 28);
            this._contourListBox.Name = "_contourListBox";
            this._contourListBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this._contourListBox.Size = new System.Drawing.Size(222, 113);
            this._contourListBox.TabIndex = 2;
            // 
            // mContextMenu
            // 
            this.mContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.mContextMenu.Name = "mContextMenu";
            this.mContextMenu.Size = new System.Drawing.Size(108, 26);
            this.mContextMenu.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this._ContextMenu_ItemClicked);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(107, 22);
            this.toolStripMenuItem1.Text = "Delete";
            // 
            // tableLayoutPanel12
            // 
            this.tableLayoutPanel12.ColumnCount = 4;
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 87F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 73F));
            this.tableLayoutPanel12.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel12.Controls.Add(this._rbtnSfPlot, 0, 0);
            this.tableLayoutPanel12.Controls.Add(this._rbtnCtPlot, 1, 0);
            this.tableLayoutPanel12.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel12.Name = "tableLayoutPanel12";
            this.tableLayoutPanel12.RowCount = 1;
            this.tableLayoutPanel12.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel12.Size = new System.Drawing.Size(319, 24);
            this.tableLayoutPanel12.TabIndex = 11;
            // 
            // _rbtnSfPlot
            // 
            this._rbtnSfPlot.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._rbtnSfPlot.Checked = true;
            this._rbtnSfPlot.Location = new System.Drawing.Point(3, 3);
            this._rbtnSfPlot.Name = "_rbtnSfPlot";
            this._rbtnSfPlot.Size = new System.Drawing.Size(67, 17);
            this._rbtnSfPlot.TabIndex = 8;
            this._rbtnSfPlot.TabStop = true;
            this._rbtnSfPlot.Text = "Surface Plot";
            this._rbtnSfPlot.UseVisualStyleBackColor = true;
            // 
            // _rbtnCtPlot
            // 
            this._rbtnCtPlot.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._rbtnCtPlot.Location = new System.Drawing.Point(90, 3);
            this._rbtnCtPlot.Name = "_rbtnCtPlot";
            this._rbtnCtPlot.Size = new System.Drawing.Size(64, 17);
            this._rbtnCtPlot.TabIndex = 9;
            this._rbtnCtPlot.Text = "Contour Plot";
            this._rbtnCtPlot.UseVisualStyleBackColor = true;
            this._rbtnCtPlot.CheckedChanged += new System.EventHandler(this._rbtnCtPlot_CheckedChanged);
            // 
            // _btnCancel
            // 
            this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.Location = new System.Drawing.Point(598, 341);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(75, 23);
            this._btnCancel.TabIndex = 4;
            this._btnCancel.Text = "Close";
            this._btnCancel.UseVisualStyleBackColor = true;
            // 
            // _btnView
            // 
            this._btnView.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnView.Location = new System.Drawing.Point(12, 341);
            this._btnView.Name = "_btnView";
            this._btnView.Size = new System.Drawing.Size(75, 23);
            this._btnView.TabIndex = 10;
            this._btnView.Text = "View";
            this._btnView.UseVisualStyleBackColor = true;
            this._btnView.Click += new System.EventHandler(this._btnView_Click);
            // 
            // AddThreeDPlotForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(688, 376);
            this.Controls.Add(this._btnView);
            this.Controls.Add(this.mTableLayoutPanel1);
            this.Controls.Add(this._btnCancel);
            this.Name = "AddThreeDPlotForm";
            this.Text = "Add 3D Graph Form";
            this.mTableLayoutPanel1.ResumeLayout(false);
            this.mXAxisGroupBox.ResumeLayout(false);
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel9.PerformLayout();
            this.mYAxisGroupBox.ResumeLayout(false);
            this.tableLayoutPanel10.ResumeLayout(false);
            this.tableLayoutPanel10.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._interpRefinement)).EndInit();
            this.Scale.ResumeLayout(false);
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.mZAxisGroupBox.ResumeLayout(false);
            this.tableLayoutPanel11.ResumeLayout(false);
            this.tableLayoutPanel11.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.mContourGroupBox.ResumeLayout(false);
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            this.mContextMenu.ResumeLayout(false);
            this.tableLayoutPanel12.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mTableLayoutPanel1;
        private System.Windows.Forms.GroupBox mXAxisGroupBox;
        private System.Windows.Forms.Label mLblXData;
        private System.Windows.Forms.GroupBox mYAxisGroupBox;
        private System.Windows.Forms.ComboBox _cmbYData;
        private System.Windows.Forms.Label mLblYData;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.GroupBox mZAxisGroupBox;
        private System.Windows.Forms.ComboBox _cmbZData;
        private System.Windows.Forms.Label mLblZAxis;
        private System.Windows.Forms.ComboBox _cmbXData;
        private System.Windows.Forms.RadioButton _rbtnSfPlot;
        private System.Windows.Forms.RadioButton _rbtnCtPlot;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox mContourGroupBox;
        private System.Windows.Forms.Button _btnContourAdd;
        private System.Windows.Forms.TextBox _txtContourAdd;
        private System.Windows.Forms.ListBox _contourListBox;
        private System.Windows.Forms.ContextMenuStrip mContextMenu;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.RadioButton _rbtnContourLabels;
        private System.Windows.Forms.RadioButton _rbtnManualLabel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton _rbtnInterpData;
        private System.Windows.Forms.TrackBar _interpRefinement;
        private System.Windows.Forms.DomainUpDown _twoDFilterCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label mLblFilter;
        private System.Windows.Forms.DomainUpDown _filterCount;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button _btnView;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel9;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel10;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel11;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.GroupBox Scale;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.TextBox _txtMaxScale;
        private System.Windows.Forms.RadioButton _rbtnAutoScale;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton _rbtnManScale;
        private System.Windows.Forms.TextBox _txtMinScale;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel12;

    }
}