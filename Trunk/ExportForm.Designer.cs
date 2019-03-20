namespace QuickMotorV2
{
    partial class ExportForm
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
            this._originalDataExportGroupBox = new System.Windows.Forms.GroupBox();
            this._btnExportOrig = new System.Windows.Forms.Button();
            this._openFileOrig = new QuickMotorV2.OpenFile();
            this._neuralNetworkDataGroupBox = new System.Windows.Forms.GroupBox();
            this._btnExportNN = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this._txtMinAngle = new System.Windows.Forms.TextBox();
            this._txtMaxAngle = new System.Windows.Forms.TextBox();
            this._txtIncAngle = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this._tbllayout = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this._txtMinCurrent = new System.Windows.Forms.TextBox();
            this._txtMaxCurrent = new System.Windows.Forms.TextBox();
            this._txtIncCurrent = new System.Windows.Forms.TextBox();
            this._openFileNN = new QuickMotorV2.OpenFile();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._btnClose = new System.Windows.Forms.Button();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.openFile1 = new QuickMotorV2.OpenFile();
            this._originalDataExportGroupBox.SuspendLayout();
            this._neuralNetworkDataGroupBox.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this._tbllayout.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // _originalDataExportGroupBox
            // 
            this._originalDataExportGroupBox.Controls.Add(this._btnExportOrig);
            this._originalDataExportGroupBox.Controls.Add(this._openFileOrig);
            this._originalDataExportGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._originalDataExportGroupBox.Location = new System.Drawing.Point(3, 3);
            this._originalDataExportGroupBox.Name = "_originalDataExportGroupBox";
            this._originalDataExportGroupBox.Size = new System.Drawing.Size(484, 102);
            this._originalDataExportGroupBox.TabIndex = 0;
            this._originalDataExportGroupBox.TabStop = false;
            this._originalDataExportGroupBox.Text = "Original Data";
            // 
            // _btnExportOrig
            // 
            this._btnExportOrig.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnExportOrig.Location = new System.Drawing.Point(395, 73);
            this._btnExportOrig.Name = "_btnExportOrig";
            this._btnExportOrig.Size = new System.Drawing.Size(75, 23);
            this._btnExportOrig.TabIndex = 1;
            this._btnExportOrig.Text = "Export";
            this._btnExportOrig.UseVisualStyleBackColor = true;
            this._btnExportOrig.Click += new System.EventHandler(this._btnExportOrig_Click);
            // 
            // _openFileOrig
            // 
            this._openFileOrig.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._openFileOrig.DefaultFile = "";
            this._openFileOrig.FileName = "";
            this._openFileOrig.HelpText = null;
            this._openFileOrig.Label = "File Name";
            this._openFileOrig.Location = new System.Drawing.Point(6, 17);
            this._openFileOrig.Name = "_openFileOrig";
            this._openFileOrig.Size = new System.Drawing.Size(467, 53);
            this._openFileOrig.TabIndex = 0;
            // 
            // _neuralNetworkDataGroupBox
            // 
            this._neuralNetworkDataGroupBox.Controls.Add(this._btnExportNN);
            this._neuralNetworkDataGroupBox.Controls.Add(this.tableLayoutPanel2);
            this._neuralNetworkDataGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._neuralNetworkDataGroupBox.Location = new System.Drawing.Point(3, 111);
            this._neuralNetworkDataGroupBox.Name = "_neuralNetworkDataGroupBox";
            this._neuralNetworkDataGroupBox.Size = new System.Drawing.Size(484, 304);
            this._neuralNetworkDataGroupBox.TabIndex = 1;
            this._neuralNetworkDataGroupBox.TabStop = false;
            this._neuralNetworkDataGroupBox.Text = "Neural Network Data";
            // 
            // _btnExportNN
            // 
            this._btnExportNN.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnExportNN.Location = new System.Drawing.Point(395, 275);
            this._btnExportNN.Name = "_btnExportNN";
            this._btnExportNN.Size = new System.Drawing.Size(75, 23);
            this._btnExportNN.TabIndex = 1;
            this._btnExportNN.Text = "Export";
            this._btnExportNN.UseVisualStyleBackColor = true;
            this._btnExportNN.Click += new System.EventHandler(this._btnExportNN_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this._openFileNN, 0, 1);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(6, 19);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(470, 250);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Controls.Add(this.groupBox3, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.groupBox2, 0, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(464, 184);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel5);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 95);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(458, 86);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Rotor Positions";
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel5.ColumnCount = 6;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.16854F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.29214F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.73034F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.41573F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.51685F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel5.Controls.Add(this.label5, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.label6, 2, 0);
            this.tableLayoutPanel5.Controls.Add(this.label7, 4, 0);
            this.tableLayoutPanel5.Controls.Add(this._txtMinAngle, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this._txtMaxAngle, 3, 0);
            this.tableLayoutPanel5.Controls.Add(this._txtIncAngle, 5, 0);
            this.tableLayoutPanel5.Location = new System.Drawing.Point(9, 24);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(403, 44);
            this.tableLayoutPanel5.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 44);
            this.label5.TabIndex = 0;
            this.label5.Text = "Min (deg)";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(127, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 44);
            this.label6.TabIndex = 1;
            this.label6.Text = "Max (deg)";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(258, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 44);
            this.label7.TabIndex = 2;
            this.label7.Text = "Inc (deg)";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _txtMinAngle
            // 
            this._txtMinAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMinAngle.Location = new System.Drawing.Point(63, 12);
            this._txtMinAngle.Name = "_txtMinAngle";
            this._txtMinAngle.Size = new System.Drawing.Size(58, 20);
            this._txtMinAngle.TabIndex = 1;
            // 
            // _txtMaxAngle
            // 
            this._txtMaxAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMaxAngle.Location = new System.Drawing.Point(189, 12);
            this._txtMaxAngle.Name = "_txtMaxAngle";
            this._txtMaxAngle.Size = new System.Drawing.Size(63, 20);
            this._txtMaxAngle.TabIndex = 2;
            // 
            // _txtIncAngle
            // 
            this._txtIncAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtIncAngle.Location = new System.Drawing.Point(303, 12);
            this._txtIncAngle.Name = "_txtIncAngle";
            this._txtIncAngle.Size = new System.Drawing.Size(97, 20);
            this._txtIncAngle.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this._tbllayout);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(458, 86);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Current";
            // 
            // _tbllayout
            // 
            this._tbllayout.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._tbllayout.ColumnCount = 6;
            this._tbllayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.32584F));
            this._tbllayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.13483F));
            this._tbllayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.16854F));
            this._tbllayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.97753F));
            this._tbllayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.35955F));
            this._tbllayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24.1573F));
            this._tbllayout.Controls.Add(this.label1, 0, 0);
            this._tbllayout.Controls.Add(this.label3, 2, 0);
            this._tbllayout.Controls.Add(this.label4, 4, 0);
            this._tbllayout.Controls.Add(this._txtMinCurrent, 1, 0);
            this._tbllayout.Controls.Add(this._txtMaxCurrent, 3, 0);
            this._tbllayout.Controls.Add(this._txtIncCurrent, 5, 0);
            this._tbllayout.Location = new System.Drawing.Point(9, 19);
            this._tbllayout.Name = "_tbllayout";
            this._tbllayout.RowCount = 1;
            this._tbllayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tbllayout.Size = new System.Drawing.Size(403, 59);
            this._tbllayout.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 59);
            this.label1.TabIndex = 0;
            this.label1.Text = "Min";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(128, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 59);
            this.label3.TabIndex = 1;
            this.label3.Text = "Max";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(259, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 59);
            this.label4.TabIndex = 2;
            this.label4.Text = "Inc";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _txtMinCurrent
            // 
            this._txtMinCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMinCurrent.Location = new System.Drawing.Point(60, 19);
            this._txtMinCurrent.Name = "_txtMinCurrent";
            this._txtMinCurrent.Size = new System.Drawing.Size(62, 20);
            this._txtMinCurrent.TabIndex = 1;
            // 
            // _txtMaxCurrent
            // 
            this._txtMaxCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMaxCurrent.Location = new System.Drawing.Point(188, 19);
            this._txtMaxCurrent.Name = "_txtMaxCurrent";
            this._txtMaxCurrent.Size = new System.Drawing.Size(65, 20);
            this._txtMaxCurrent.TabIndex = 2;
            // 
            // _txtIncCurrent
            // 
            this._txtIncCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtIncCurrent.Location = new System.Drawing.Point(308, 19);
            this._txtIncCurrent.Name = "_txtIncCurrent";
            this._txtIncCurrent.Size = new System.Drawing.Size(92, 20);
            this._txtIncCurrent.TabIndex = 3;
            // 
            // _openFileNN
            // 
            this._openFileNN.DefaultFile = "";
            this._openFileNN.Dock = System.Windows.Forms.DockStyle.Fill;
            this._openFileNN.FileName = "";
            this._openFileNN.HelpText = null;
            this._openFileNN.Label = "File Name";
            this._openFileNN.Location = new System.Drawing.Point(3, 193);
            this._openFileNN.Name = "_openFileNN";
            this._openFileNN.Size = new System.Drawing.Size(464, 54);
            this._openFileNN.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this._neuralNetworkDataGroupBox, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this._originalDataExportGroupBox, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(490, 418);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnClose.Location = new System.Drawing.Point(427, 449);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(75, 23);
            this._btnClose.TabIndex = 1;
            this._btnClose.Text = "Close";
            this._btnClose.UseVisualStyleBackColor = true;
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // openFile1
            // 
            this.openFile1.DefaultFile = "";
            this.openFile1.FileName = "";
            this.openFile1.HelpText = null;
            this.openFile1.Label = "File Name";
            this.openFile1.Location = new System.Drawing.Point(6, 32);
            this.openFile1.Name = "openFile1";
            this.openFile1.Size = new System.Drawing.Size(600, 53);
            this.openFile1.TabIndex = 0;
            // 
            // ExportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 484);
            this.Controls.Add(this._btnClose);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "ExportForm";
            this.Text = "ExportForm";
            this._originalDataExportGroupBox.ResumeLayout(false);
            this._neuralNetworkDataGroupBox.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this._tbllayout.ResumeLayout(false);
            this._tbllayout.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox _originalDataExportGroupBox;
        private System.Windows.Forms.GroupBox _neuralNetworkDataGroupBox;
        private OpenFile _openFileOrig;
        private OpenFile openFile1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button _btnClose;
        private System.Windows.Forms.Button _btnExportOrig;
        private System.Windows.Forms.Button _btnExportNN;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private OpenFile _openFileNN;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox _txtMinAngle;
        private System.Windows.Forms.TextBox _txtMaxAngle;
        private System.Windows.Forms.TextBox _txtIncAngle;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel _tbllayout;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox _txtMinCurrent;
        private System.Windows.Forms.TextBox _txtMaxCurrent;
        private System.Windows.Forms.TextBox _txtIncCurrent;
        private System.Windows.Forms.ErrorProvider _errorProvider;
    }
}