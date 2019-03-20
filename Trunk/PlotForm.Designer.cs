namespace QuickMotorV2
{
    partial class PlotForm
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._neuralNetworkDataGroupBox = new System.Windows.Forms.GroupBox();
            this._btnExportNN = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this._tbllayout = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this._txtMinCurrent = new System.Windows.Forms.TextBox();
            this._txtMaxCurrent = new System.Windows.Forms.TextBox();
            this._txtIncCurrent = new System.Windows.Forms.TextBox();
            this._originalDataExportGroupBox = new System.Windows.Forms.GroupBox();
            this._btnExportOrig = new System.Windows.Forms.Button();
            this._btnClose = new System.Windows.Forms.Button();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this._txtIncAngle = new System.Windows.Forms.TextBox();
            this._txtMaxAngle = new System.Windows.Forms.TextBox();
            this._txtMinAngle = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this._btnPlotBoth = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this._neuralNetworkDataGroupBox.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this._tbllayout.SuspendLayout();
            this._originalDataExportGroupBox.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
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
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(421, 273);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // _neuralNetworkDataGroupBox
            // 
            this._neuralNetworkDataGroupBox.Controls.Add(this._btnExportNN);
            this._neuralNetworkDataGroupBox.Controls.Add(this.tableLayoutPanel2);
            this._neuralNetworkDataGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._neuralNetworkDataGroupBox.Location = new System.Drawing.Point(3, 54);
            this._neuralNetworkDataGroupBox.Name = "_neuralNetworkDataGroupBox";
            this._neuralNetworkDataGroupBox.Size = new System.Drawing.Size(415, 216);
            this._neuralNetworkDataGroupBox.TabIndex = 1;
            this._neuralNetworkDataGroupBox.TabStop = false;
            this._neuralNetworkDataGroupBox.Text = "Neural Network Data";
            // 
            // _btnExportNN
            // 
            this._btnExportNN.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnExportNN.Location = new System.Drawing.Point(326, 187);
            this._btnExportNN.Name = "_btnExportNN";
            this._btnExportNN.Size = new System.Drawing.Size(75, 23);
            this._btnExportNN.TabIndex = 1;
            this._btnExportNN.Text = "Plot";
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
            this.tableLayoutPanel2.Location = new System.Drawing.Point(6, 19);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(401, 162);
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
            this.tableLayoutPanel4.Size = new System.Drawing.Size(395, 156);
            this.tableLayoutPanel4.TabIndex = 11;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this._tbllayout);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(389, 72);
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
            this._tbllayout.Size = new System.Drawing.Size(334, 45);
            this._tbllayout.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "Min";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(106, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 45);
            this.label3.TabIndex = 1;
            this.label3.Text = "Max";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(215, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 45);
            this.label4.TabIndex = 2;
            this.label4.Text = "Inc";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _txtMinCurrent
            // 
            this._txtMinCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMinCurrent.Location = new System.Drawing.Point(50, 12);
            this._txtMinCurrent.Name = "_txtMinCurrent";
            this._txtMinCurrent.Size = new System.Drawing.Size(50, 20);
            this._txtMinCurrent.TabIndex = 1;
            // 
            // _txtMaxCurrent
            // 
            this._txtMaxCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMaxCurrent.Location = new System.Drawing.Point(156, 12);
            this._txtMaxCurrent.Name = "_txtMaxCurrent";
            this._txtMaxCurrent.Size = new System.Drawing.Size(53, 20);
            this._txtMaxCurrent.TabIndex = 2;
            // 
            // _txtIncCurrent
            // 
            this._txtIncCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtIncCurrent.Location = new System.Drawing.Point(255, 12);
            this._txtIncCurrent.Name = "_txtIncCurrent";
            this._txtIncCurrent.Size = new System.Drawing.Size(76, 20);
            this._txtIncCurrent.TabIndex = 3;
            // 
            // _originalDataExportGroupBox
            // 
            this._originalDataExportGroupBox.Controls.Add(this._btnExportOrig);
            this._originalDataExportGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._originalDataExportGroupBox.Location = new System.Drawing.Point(3, 3);
            this._originalDataExportGroupBox.Name = "_originalDataExportGroupBox";
            this._originalDataExportGroupBox.Size = new System.Drawing.Size(415, 45);
            this._originalDataExportGroupBox.TabIndex = 0;
            this._originalDataExportGroupBox.TabStop = false;
            this._originalDataExportGroupBox.Text = "Original Data";
            // 
            // _btnExportOrig
            // 
            this._btnExportOrig.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnExportOrig.Location = new System.Drawing.Point(326, 16);
            this._btnExportOrig.Name = "_btnExportOrig";
            this._btnExportOrig.Size = new System.Drawing.Size(75, 23);
            this._btnExportOrig.TabIndex = 0;
            this._btnExportOrig.Text = "Plot";
            this._btnExportOrig.UseVisualStyleBackColor = true;
            this._btnExportOrig.Click += new System.EventHandler(this._btnExportOrig_Click);
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnClose.Location = new System.Drawing.Point(358, 299);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(75, 23);
            this._btnClose.TabIndex = 2;
            this._btnClose.Text = "Close";
            this._btnClose.UseVisualStyleBackColor = true;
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
            this.tableLayoutPanel5.Location = new System.Drawing.Point(9, 19);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(334, 47);
            this.tableLayoutPanel5.TabIndex = 9;
            // 
            // _txtIncAngle
            // 
            this._txtIncAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtIncAngle.Location = new System.Drawing.Point(252, 13);
            this._txtIncAngle.Name = "_txtIncAngle";
            this._txtIncAngle.Size = new System.Drawing.Size(79, 20);
            this._txtIncAngle.TabIndex = 3;
            // 
            // _txtMaxAngle
            // 
            this._txtMaxAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMaxAngle.Location = new System.Drawing.Point(157, 13);
            this._txtMaxAngle.Name = "_txtMaxAngle";
            this._txtMaxAngle.Size = new System.Drawing.Size(51, 20);
            this._txtMaxAngle.TabIndex = 2;
            // 
            // _txtMinAngle
            // 
            this._txtMinAngle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMinAngle.Location = new System.Drawing.Point(53, 13);
            this._txtMinAngle.Name = "_txtMinAngle";
            this._txtMinAngle.Size = new System.Drawing.Size(47, 20);
            this._txtMinAngle.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(214, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 47);
            this.label7.TabIndex = 2;
            this.label7.Text = "Inc (deg)";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(106, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 47);
            this.label6.TabIndex = 1;
            this.label6.Text = "Max (deg)";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 47);
            this.label5.TabIndex = 0;
            this.label5.Text = "Min (deg)";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel5);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 81);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(389, 72);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Rotor Positions";
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // _btnPlotBoth
            // 
            this._btnPlotBoth.Location = new System.Drawing.Point(12, 299);
            this._btnPlotBoth.Name = "_btnPlotBoth";
            this._btnPlotBoth.Size = new System.Drawing.Size(75, 23);
            this._btnPlotBoth.TabIndex = 1;
            this._btnPlotBoth.Text = "Plot Both";
            this._btnPlotBoth.UseVisualStyleBackColor = true;
            this._btnPlotBoth.Click += new System.EventHandler(this._btnPlotBoth_Click);
            // 
            // PlotForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(445, 334);
            this.Controls.Add(this._btnPlotBoth);
            this.Controls.Add(this._btnClose);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "PlotForm";
            this.Text = "Plot Form";
            this.tableLayoutPanel1.ResumeLayout(false);
            this._neuralNetworkDataGroupBox.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this._tbllayout.ResumeLayout(false);
            this._tbllayout.PerformLayout();
            this._originalDataExportGroupBox.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox _neuralNetworkDataGroupBox;
        private System.Windows.Forms.Button _btnExportNN;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel _tbllayout;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox _txtMinCurrent;
        private System.Windows.Forms.TextBox _txtMaxCurrent;
        private System.Windows.Forms.TextBox _txtIncCurrent;
        private System.Windows.Forms.GroupBox _originalDataExportGroupBox;
        private System.Windows.Forms.Button _btnExportOrig;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox _txtMinAngle;
        private System.Windows.Forms.TextBox _txtMaxAngle;
        private System.Windows.Forms.TextBox _txtIncAngle;
        private System.Windows.Forms.Button _btnClose;
        private System.Windows.Forms.ErrorProvider _errorProvider;
        private System.Windows.Forms.Button _btnPlotBoth;
    }
}