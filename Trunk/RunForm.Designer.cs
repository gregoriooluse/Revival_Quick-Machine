namespace QuickMotorV2
{
    partial class RunForm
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
            this._baseTableLayoutPannel = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._txtNumFemmProcesses = new System.Windows.Forms.TextBox();
            this._btnOk = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this._lblNumProcesses = new System.Windows.Forms.Label();
            this._lblNumSim = new System.Windows.Forms.Label();
            this._folderFilesUserControl = new QuickMotorV2.FolderFilesUserControl();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this._baseTableLayoutPannel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // _baseTableLayoutPannel
            // 
            this._baseTableLayoutPannel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._baseTableLayoutPannel.ColumnCount = 1;
            this._baseTableLayoutPannel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._baseTableLayoutPannel.Controls.Add(this.tableLayoutPanel1, 0, 1);
            this._baseTableLayoutPannel.Controls.Add(this._folderFilesUserControl, 0, 0);
            this._baseTableLayoutPannel.Location = new System.Drawing.Point(12, 12);
            this._baseTableLayoutPannel.Name = "_baseTableLayoutPannel";
            this._baseTableLayoutPannel.RowCount = 2;
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._baseTableLayoutPannel.Size = new System.Drawing.Size(463, 471);
            this._baseTableLayoutPannel.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.39676F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.60324F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 119F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tableLayoutPanel1.Controls.Add(this._txtNumFemmProcesses, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this._btnOk, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this._btnCancel, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 421);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(457, 47);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // _txtNumFemmProcesses
            // 
            this._txtNumFemmProcesses.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._txtNumFemmProcesses.Location = new System.Drawing.Point(168, 3);
            this._txtNumFemmProcesses.Name = "_txtNumFemmProcesses";
            this._txtNumFemmProcesses.Size = new System.Drawing.Size(78, 20);
            this._txtNumFemmProcesses.TabIndex = 1;
            // 
            // _btnOk
            // 
            this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOk.Location = new System.Drawing.Point(379, 21);
            this._btnOk.Name = "_btnOk";
            this._btnOk.Size = new System.Drawing.Size(75, 23);
            this._btnOk.TabIndex = 2;
            this._btnOk.Text = "Ok";
            this._btnOk.UseVisualStyleBackColor = true;
            this._btnOk.Click += new System.EventHandler(this._btnOk_Click);
            // 
            // _btnCancel
            // 
            this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancel.Location = new System.Drawing.Point(290, 21);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(75, 23);
            this._btnCancel.TabIndex = 3;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseVisualStyleBackColor = true;
            this._btnCancel.Click += new System.EventHandler(this._btnCancel_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this._lblNumProcesses, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this._lblNumSim, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(159, 41);
            this.tableLayoutPanel2.TabIndex = 4;
            // 
            // _lblNumProcesses
            // 
            this._lblNumProcesses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._lblNumProcesses.Location = new System.Drawing.Point(3, 0);
            this._lblNumProcesses.Name = "_lblNumProcesses";
            this._lblNumProcesses.Size = new System.Drawing.Size(153, 20);
            this._lblNumProcesses.TabIndex = 1;
            this._lblNumProcesses.Text = "Number of Femm Processes";
            // 
            // _lblNumSim
            // 
            this._lblNumSim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._lblNumSim.AutoSize = true;
            this._lblNumSim.Location = new System.Drawing.Point(3, 28);
            this._lblNumSim.Name = "_lblNumSim";
            this._lblNumSim.Size = new System.Drawing.Size(124, 13);
            this._lblNumSim.TabIndex = 2;
            this._lblNumSim.Text = "Number of Simulations = ";
            // 
            // _folderFilesUserControl
            // 
            this._folderFilesUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._folderFilesUserControl.Location = new System.Drawing.Point(3, 3);
            this._folderFilesUserControl.Name = "_folderFilesUserControl";
            this._folderFilesUserControl.Size = new System.Drawing.Size(457, 412);
            this._folderFilesUserControl.TabIndex = 5;
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // RunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(487, 495);
            this.Controls.Add(this._baseTableLayoutPannel);
            this.Name = "RunForm";
            this.Text = "Run Form";
            this._baseTableLayoutPannel.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _baseTableLayoutPannel;
        private System.Windows.Forms.ErrorProvider _errorProvider;
        private FolderFilesUserControl _folderFilesUserControl;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox _txtNumFemmProcesses;
        private System.Windows.Forms.Button _btnOk;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label _lblNumProcesses;
        private System.Windows.Forms.Label _lblNumSim;

    }
}