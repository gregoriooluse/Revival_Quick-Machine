namespace QuickMotorV2
{
    partial class ObjectShape <T>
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
            this._pictureBox = new System.Windows.Forms.PictureBox();
            this._contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this._deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._interpolateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._snapGridGroupBox = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._angleInputControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._radiusInputControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._chkSnapGridOn = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this._btnSymLeft = new System.Windows.Forms.Button();
            this._btnSymRight = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this._pointsDataGridView = new System.Windows.Forms.DataGridView();
            this._idPointsDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._xDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._pointDataViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._yDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._angleDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._radiusDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this._arcDataGridView = new System.Windows.Forms.DataGridView();
            this._idArcsDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._arcAngleDataGridView = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._arcDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._btnOk = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._toolStrip1 = new System.Windows.Forms.ToolStrip();
            this._fitToolStripButton = new System.Windows.Forms.ToolStripButton();
            this._fullToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this._selectToolStripButton = new System.Windows.Forms.ToolStripButton();
            this._drawZoomToolStripButton = new System.Windows.Forms.ToolStripButton();
            this._panToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this._btnShowId = new System.Windows.Forms.ToolStripButton();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this._pictureBox)).BeginInit();
            this._contextMenuStrip.SuspendLayout();
            this._tableLayoutPanel1.SuspendLayout();
            this._snapGridGroupBox.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._pointsDataGridView)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._arcDataGridView)).BeginInit();
            this._toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // _pictureBox
            // 
            this._pictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._pictureBox.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this._pictureBox.ContextMenuStrip = this._contextMenuStrip;
            this._pictureBox.Location = new System.Drawing.Point(343, 28);
            this._pictureBox.Name = "_pictureBox";
            this._pictureBox.Size = new System.Drawing.Size(797, 722);
            this._pictureBox.TabIndex = 0;
            this._pictureBox.TabStop = false;
            this._pictureBox.Paint += new System.Windows.Forms.PaintEventHandler(this.PictureBoxPaint);
            this._pictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PictureBoxMouseDown);
            this._pictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PictureBoxMouseMove);
            this._pictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PictureBoxMouseUp);
            // 
            // _contextMenuStrip
            // 
            this._contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._deleteToolStripMenuItem,
            this._interpolateToolStripMenuItem});
            this._contextMenuStrip.Name = "_contextMenuStrip";
            this._contextMenuStrip.Size = new System.Drawing.Size(132, 48);
            this._contextMenuStrip.Opening += new System.ComponentModel.CancelEventHandler(this.ContextMenuStripOpening);
            // 
            // _deleteToolStripMenuItem
            // 
            this._deleteToolStripMenuItem.Name = "_deleteToolStripMenuItem";
            this._deleteToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this._deleteToolStripMenuItem.Text = "Delete";
            this._deleteToolStripMenuItem.Click += new System.EventHandler(this.DeleteToolStripMenuItemClick);
            // 
            // _interpolateToolStripMenuItem
            // 
            this._interpolateToolStripMenuItem.Name = "_interpolateToolStripMenuItem";
            this._interpolateToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this._interpolateToolStripMenuItem.Text = "Interpolate";
            this._interpolateToolStripMenuItem.Visible = false;
            this._interpolateToolStripMenuItem.Click += new System.EventHandler(this.InterpolateToolStripMenuItemClick);
            // 
            // _tableLayoutPanel1
            // 
            this._tableLayoutPanel1.ColumnCount = 1;
            this._tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tableLayoutPanel1.Controls.Add(this._snapGridGroupBox, 0, 3);
            this._tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 2);
            this._tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this._tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 1);
            this._tableLayoutPanel1.Location = new System.Drawing.Point(14, 30);
            this._tableLayoutPanel1.Name = "_tableLayoutPanel1";
            this._tableLayoutPanel1.RowCount = 4;
            this._tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 41.66667F));
            this._tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 41.66667F));
            this._tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this._tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this._tableLayoutPanel1.Size = new System.Drawing.Size(323, 720);
            this._tableLayoutPanel1.TabIndex = 1;
            // 
            // _snapGridGroupBox
            // 
            this._snapGridGroupBox.Controls.Add(this.tableLayoutPanel1);
            this._snapGridGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._snapGridGroupBox.Location = new System.Drawing.Point(3, 607);
            this._snapGridGroupBox.Name = "_snapGridGroupBox";
            this._snapGridGroupBox.Size = new System.Drawing.Size(317, 110);
            this._snapGridGroupBox.TabIndex = 2;
            this._snapGridGroupBox.TabStop = false;
            this._snapGridGroupBox.Text = "Snap Grid";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this._angleInputControl, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this._radiusInputControl, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this._chkSnapGridOn, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33112F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33444F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33445F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(311, 91);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // _angleInputControl
            // 
            this._angleInputControl.BindingName = "SnapGridAngle";
            this._angleInputControl.BindingSource = null;
            this._angleInputControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._angleInputControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._angleInputControl.HelpPic = null;
            this._angleInputControl.HelpText = "Angle increament for snap grid";
            this._angleInputControl.InputName = "Angle";
            this._angleInputControl.Location = new System.Drawing.Point(3, 33);
            this._angleInputControl.Name = "_angleInputControl";
            this._angleInputControl.Priority = 0;
            this._angleInputControl.Size = new System.Drawing.Size(305, 24);
            this._angleInputControl.TabIndex = 3;
            this._angleInputControl.Units = "Deg";
            this._angleInputControl.Value = 0D;
            // 
            // _radiusInputControl
            // 
            this._radiusInputControl.BindingName = "SnapGridRadius";
            this._radiusInputControl.BindingSource = null;
            this._radiusInputControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._radiusInputControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._radiusInputControl.HelpPic = null;
            this._radiusInputControl.HelpText = "Raidus increment for snap grid";
            this._radiusInputControl.InputName = "Radius";
            this._radiusInputControl.Location = new System.Drawing.Point(3, 63);
            this._radiusInputControl.Name = "_radiusInputControl";
            this._radiusInputControl.Priority = 0;
            this._radiusInputControl.Size = new System.Drawing.Size(305, 25);
            this._radiusInputControl.TabIndex = 2;
            this._radiusInputControl.Units = "";
            this._radiusInputControl.Value = 0D;
            // 
            // _chkSnapGridOn
            // 
            this._chkSnapGridOn.AutoSize = true;
            this._chkSnapGridOn.Checked = true;
            this._chkSnapGridOn.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkSnapGridOn.Dock = System.Windows.Forms.DockStyle.Fill;
            this._chkSnapGridOn.Location = new System.Drawing.Point(3, 3);
            this._chkSnapGridOn.Name = "_chkSnapGridOn";
            this._chkSnapGridOn.Size = new System.Drawing.Size(305, 24);
            this._chkSnapGridOn.TabIndex = 4;
            this._chkSnapGridOn.Text = "Snap Grid On";
            this._chkSnapGridOn.UseVisualStyleBackColor = true;
            this._chkSnapGridOn.CheckedChanged += new System.EventHandler(this.ChkSnapGridOnCheckedChanged);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.07829F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.92171F));
            this.tableLayoutPanel2.Controls.Add(this._btnSymLeft, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this._btnSymRight, 1, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 571);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(289, 30);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // _btnSymLeft
            // 
            this._btnSymLeft.Location = new System.Drawing.Point(3, 3);
            this._btnSymLeft.Name = "_btnSymLeft";
            this._btnSymLeft.Size = new System.Drawing.Size(97, 23);
            this._btnSymLeft.TabIndex = 0;
            this._btnSymLeft.Text = "Copy Left Side";
            this._btnSymLeft.UseVisualStyleBackColor = true;
            this._btnSymLeft.Click += new System.EventHandler(this.BtnSymLeftClick);
            // 
            // _btnSymRight
            // 
            this._btnSymRight.Location = new System.Drawing.Point(113, 3);
            this._btnSymRight.Name = "_btnSymRight";
            this._btnSymRight.Size = new System.Drawing.Size(97, 23);
            this._btnSymRight.TabIndex = 1;
            this._btnSymRight.Text = "Copy Right Side";
            this._btnSymRight.UseVisualStyleBackColor = true;
            this._btnSymRight.Click += new System.EventHandler(this.BtnSymRightClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this._pointsDataGridView);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(317, 278);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Points";
            // 
            // _pointsDataGridView
            // 
            this._pointsDataGridView.AllowUserToAddRows = false;
            this._pointsDataGridView.AllowUserToDeleteRows = false;
            this._pointsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._pointsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._idPointsDataGridViewColumn,
            this._xDataGridViewColumn,
            this._pointDataViewColumn,
            this._yDataGridViewColumn,
            this._angleDataGridViewColumn,
            this._radiusDataGridViewColumn});
            this._pointsDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pointsDataGridView.Location = new System.Drawing.Point(3, 16);
            this._pointsDataGridView.Name = "_pointsDataGridView";
            this._pointsDataGridView.Size = new System.Drawing.Size(311, 259);
            this._pointsDataGridView.TabIndex = 4;
            this._pointsDataGridView.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this._pointsDataGridView_CellEndEdit);
            // 
            // _idPointsDataGridViewColumn
            // 
            this._idPointsDataGridViewColumn.HeaderText = "Id";
            this._idPointsDataGridViewColumn.Name = "_idPointsDataGridViewColumn";
            this._idPointsDataGridViewColumn.Width = 35;
            // 
            // _xDataGridViewColumn
            // 
            this._xDataGridViewColumn.HeaderText = "X";
            this._xDataGridViewColumn.Name = "_xDataGridViewColumn";
            this._xDataGridViewColumn.Width = 60;
            // 
            // _pointDataViewColumn
            // 
            this._pointDataViewColumn.HeaderText = "";
            this._pointDataViewColumn.Name = "_pointDataViewColumn";
            this._pointDataViewColumn.Visible = false;
            // 
            // _yDataGridViewColumn
            // 
            this._yDataGridViewColumn.HeaderText = "Y";
            this._yDataGridViewColumn.Name = "_yDataGridViewColumn";
            this._yDataGridViewColumn.Width = 60;
            // 
            // _angleDataGridViewColumn
            // 
            this._angleDataGridViewColumn.HeaderText = "Angle";
            this._angleDataGridViewColumn.Name = "_angleDataGridViewColumn";
            this._angleDataGridViewColumn.Width = 60;
            // 
            // _radiusDataGridViewColumn
            // 
            this._radiusDataGridViewColumn.HeaderText = "Radius";
            this._radiusDataGridViewColumn.Name = "_radiusDataGridViewColumn";
            this._radiusDataGridViewColumn.Width = 60;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this._arcDataGridView);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 287);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(317, 278);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Arcs";
            // 
            // _arcDataGridView
            // 
            this._arcDataGridView.AllowUserToAddRows = false;
            this._arcDataGridView.AllowUserToDeleteRows = false;
            this._arcDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._arcDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._idArcsDataGridViewColumn,
            this._arcAngleDataGridView,
            this._arcDataGridViewColumn});
            this._arcDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._arcDataGridView.Location = new System.Drawing.Point(3, 16);
            this._arcDataGridView.Name = "_arcDataGridView";
            this._arcDataGridView.Size = new System.Drawing.Size(311, 259);
            this._arcDataGridView.TabIndex = 3;
            this._arcDataGridView.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this._arcDataGridView_CellEndEdit);
            // 
            // _idArcsDataGridViewColumn
            // 
            this._idArcsDataGridViewColumn.HeaderText = "Id\'";
            this._idArcsDataGridViewColumn.Name = "_idArcsDataGridViewColumn";
            this._idArcsDataGridViewColumn.Width = 35;
            // 
            // _arcAngleDataGridView
            // 
            this._arcAngleDataGridView.HeaderText = "Angle";
            this._arcAngleDataGridView.Name = "_arcAngleDataGridView";
            this._arcAngleDataGridView.Width = 240;
            // 
            // _arcDataGridViewColumn
            // 
            this._arcDataGridViewColumn.HeaderText = "";
            this._arcDataGridViewColumn.Name = "_arcDataGridViewColumn";
            this._arcDataGridViewColumn.Visible = false;
            // 
            // _btnOk
            // 
            this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOk.Location = new System.Drawing.Point(1067, 757);
            this._btnOk.Name = "_btnOk";
            this._btnOk.Size = new System.Drawing.Size(75, 23);
            this._btnOk.TabIndex = 2;
            this._btnOk.Text = "OK";
            this._btnOk.UseVisualStyleBackColor = true;
            this._btnOk.Click += new System.EventHandler(this.BtnOkClick);
            // 
            // _btnCancel
            // 
            this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancel.Location = new System.Drawing.Point(986, 758);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(75, 23);
            this._btnCancel.TabIndex = 3;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseVisualStyleBackColor = true;
            this._btnCancel.Click += new System.EventHandler(this.BtnCancelClick);
            // 
            // _toolStrip1
            // 
            this._toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._fitToolStripButton,
            this._fullToolStripButton,
            this.toolStripSeparator1,
            this._selectToolStripButton,
            this._drawZoomToolStripButton,
            this._panToolStripButton,
            this.toolStripSeparator2,
            this._btnShowId});
            this._toolStrip1.Location = new System.Drawing.Point(0, 0);
            this._toolStrip1.Name = "_toolStrip1";
            this._toolStrip1.Size = new System.Drawing.Size(1152, 25);
            this._toolStrip1.TabIndex = 4;
            this._toolStrip1.Text = "toolStrip1";
            // 
            // _fitToolStripButton
            // 
            this._fitToolStripButton.Image = global::QuickMotorV2.Properties.Resources.Zoom_In_16x16;
            this._fitToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this._fitToolStripButton.Name = "_fitToolStripButton";
            this._fitToolStripButton.Size = new System.Drawing.Size(40, 22);
            this._fitToolStripButton.Text = "Fit";
            this._fitToolStripButton.ToolTipText = "Zoom in on the object being shaped";
            this._fitToolStripButton.Click += new System.EventHandler(this.FitToolStripButtonClick);
            // 
            // _fullToolStripButton
            // 
            this._fullToolStripButton.Image = global::QuickMotorV2.Properties.Resources.Zoom_Out_16x16;
            this._fullToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this._fullToolStripButton.Name = "_fullToolStripButton";
            this._fullToolStripButton.Size = new System.Drawing.Size(46, 22);
            this._fullToolStripButton.Text = "Full";
            this._fullToolStripButton.ToolTipText = "Zoom out to view the full motor";
            this._fullToolStripButton.Click += new System.EventHandler(this.FullToolStripButtonClick);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // _selectToolStripButton
            // 
            this._selectToolStripButton.Checked = true;
            this._selectToolStripButton.CheckState = System.Windows.Forms.CheckState.Checked;
            this._selectToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._selectToolStripButton.Image = global::QuickMotorV2.Properties.Resources.cursor;
            this._selectToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this._selectToolStripButton.Name = "_selectToolStripButton";
            this._selectToolStripButton.Size = new System.Drawing.Size(23, 22);
            this._selectToolStripButton.Text = "toolStripButton3";
            this._selectToolStripButton.ToolTipText = "Select";
            this._selectToolStripButton.Click += new System.EventHandler(this.SelectToolStripButtonClick);
            // 
            // _drawZoomToolStripButton
            // 
            this._drawZoomToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._drawZoomToolStripButton.Image = global::QuickMotorV2.Properties.Resources.A_ZoomMarquee_Sm_N;
            this._drawZoomToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this._drawZoomToolStripButton.Name = "_drawZoomToolStripButton";
            this._drawZoomToolStripButton.Size = new System.Drawing.Size(23, 22);
            this._drawZoomToolStripButton.Text = "Draw zoom";
            this._drawZoomToolStripButton.Click += new System.EventHandler(this.DrawZoomToolStripButtonClick);
            // 
            // _panToolStripButton
            // 
            this._panToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._panToolStripButton.Image = global::QuickMotorV2.Properties.Resources.cursor_openhand;
            this._panToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this._panToolStripButton.Name = "_panToolStripButton";
            this._panToolStripButton.Size = new System.Drawing.Size(23, 22);
            this._panToolStripButton.Text = "toolStripButton5";
            this._panToolStripButton.ToolTipText = "Pan";
            this._panToolStripButton.Click += new System.EventHandler(this.PanToolStripButtonClick);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // _btnShowId
            // 
            this._btnShowId.CheckOnClick = true;
            this._btnShowId.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this._btnShowId.ImageTransparentColor = System.Drawing.Color.Magenta;
            this._btnShowId.Name = "_btnShowId";
            this._btnShowId.Size = new System.Drawing.Size(53, 22);
            this._btnShowId.Text = "Show Id";
            this._btnShowId.Click += new System.EventHandler(this._btnShowId_Click);
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // ObjectShape
            // 
            this.ClientSize = new System.Drawing.Size(1152, 792);
            this.Controls.Add(this._toolStrip1);
            this.Controls.Add(this._tableLayoutPanel1);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._pictureBox);
            this.Controls.Add(this._btnOk);
            this.Name = "ObjectShape";
            this.Text = "Advanced Shape";
            ((System.ComponentModel.ISupportInitialize)(this._pictureBox)).EndInit();
            this._contextMenuStrip.ResumeLayout(false);
            this._tableLayoutPanel1.ResumeLayout(false);
            this._snapGridGroupBox.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._pointsDataGridView)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._arcDataGridView)).EndInit();
            this._toolStrip1.ResumeLayout(false);
            this._toolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox _pictureBox;
        private System.Windows.Forms.TableLayoutPanel _tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button _btnSymLeft;
        private System.Windows.Forms.Button _btnSymRight;
        private System.Windows.Forms.Button _btnOk;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.ContextMenuStrip _contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem _deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _interpolateToolStripMenuItem;
        private System.Windows.Forms.ToolStrip _toolStrip1;
        private System.Windows.Forms.ToolStripButton _fitToolStripButton;
        private System.Windows.Forms.ToolStripButton _fullToolStripButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton _selectToolStripButton;
        private System.Windows.Forms.ToolStripButton _drawZoomToolStripButton;
        private System.Windows.Forms.ToolStripButton _panToolStripButton;
        private System.Windows.Forms.GroupBox _snapGridGroupBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private ButtonDoubleInputControl _angleInputControl;
        private ButtonDoubleInputControl _radiusInputControl;
        private System.Windows.Forms.CheckBox _chkSnapGridOn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView _pointsDataGridView;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView _arcDataGridView;
        private System.Windows.Forms.ErrorProvider _errorProvider;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton _btnShowId;
        private System.Windows.Forms.DataGridViewTextBoxColumn _idPointsDataGridViewColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _xDataGridViewColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _pointDataViewColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _yDataGridViewColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _angleDataGridViewColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _radiusDataGridViewColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _idArcsDataGridViewColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _arcAngleDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn _arcDataGridViewColumn;
    }
}