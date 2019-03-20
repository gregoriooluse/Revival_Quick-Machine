namespace QuickMotorV2
{
    partial class OpenFolder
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._baseTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this._btnBrowse = new System.Windows.Forms.Button();
            this._lblFolderName = new System.Windows.Forms.Label();
            this._txtFileName = new System.Windows.Forms.TextBox();
            this._lblStartFileName = new System.Windows.Forms.Label();
            this._txtStartFileName = new System.Windows.Forms.TextBox();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this._helpToolTip = new System.Windows.Forms.ToolTip(this.components);
            this._baseTableLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // _baseTableLayoutPanel
            // 
            this._baseTableLayoutPanel.ColumnCount = 3;
            this._baseTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this._baseTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._baseTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this._baseTableLayoutPanel.Controls.Add(this._btnBrowse, 2, 0);
            this._baseTableLayoutPanel.Controls.Add(this._lblFolderName, 0, 0);
            this._baseTableLayoutPanel.Controls.Add(this._txtFileName, 1, 0);
            this._baseTableLayoutPanel.Controls.Add(this._lblStartFileName, 0, 1);
            this._baseTableLayoutPanel.Controls.Add(this._txtStartFileName, 1, 1);
            this._baseTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._baseTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this._baseTableLayoutPanel.Name = "_baseTableLayoutPanel";
            this._baseTableLayoutPanel.RowCount = 2;
            this._baseTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._baseTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._baseTableLayoutPanel.Size = new System.Drawing.Size(640, 97);
            this._baseTableLayoutPanel.TabIndex = 0;
            // 
            // _btnBrowse
            // 
            this._btnBrowse.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._btnBrowse.Location = new System.Drawing.Point(562, 12);
            this._btnBrowse.Name = "_btnBrowse";
            this._btnBrowse.Size = new System.Drawing.Size(75, 23);
            this._btnBrowse.TabIndex = 2;
            this._btnBrowse.Text = "Browse";
            this._btnBrowse.UseVisualStyleBackColor = true;
            this._btnBrowse.Click += new System.EventHandler(this._btnBrowse_Click);
            // 
            // _lblFolderName
            // 
            this._lblFolderName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._lblFolderName.AutoSize = true;
            this._lblFolderName.Location = new System.Drawing.Point(3, 17);
            this._lblFolderName.Name = "_lblFolderName";
            this._lblFolderName.Size = new System.Drawing.Size(67, 13);
            this._lblFolderName.TabIndex = 0;
            this._lblFolderName.Text = "Folder Name";
            // 
            // _txtFileName
            // 
            this._txtFileName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtFileName.Location = new System.Drawing.Point(103, 14);
            this._txtFileName.Name = "_txtFileName";
            this._txtFileName.Size = new System.Drawing.Size(434, 20);
            this._txtFileName.TabIndex = 1;
            // 
            // _lblStartFileName
            // 
            this._lblStartFileName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._lblStartFileName.AutoSize = true;
            this._lblStartFileName.Location = new System.Drawing.Point(3, 66);
            this._lblStartFileName.Name = "_lblStartFileName";
            this._lblStartFileName.Size = new System.Drawing.Size(94, 13);
            this._lblStartFileName.TabIndex = 3;
            this._lblStartFileName.Text = "Start File Name";
            // 
            // _txtStartFileName
            // 
            this._txtStartFileName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtStartFileName.Location = new System.Drawing.Point(103, 62);
            this._txtStartFileName.Name = "_txtStartFileName";
            this._txtStartFileName.Size = new System.Drawing.Size(434, 20);
            this._txtStartFileName.TabIndex = 4;
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // OpenFolder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._baseTableLayoutPanel);
            this.Name = "OpenFolder";
            this.Size = new System.Drawing.Size(640, 97);
            this._baseTableLayoutPanel.ResumeLayout(false);
            this._baseTableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _baseTableLayoutPanel;
        private System.Windows.Forms.Button _btnBrowse;
        private System.Windows.Forms.Label _lblFolderName;
        private System.Windows.Forms.TextBox _txtFileName;
        private System.Windows.Forms.Label _lblStartFileName;
        private System.Windows.Forms.TextBox _txtStartFileName;
        private System.Windows.Forms.ErrorProvider _errorProvider;
        private System.Windows.Forms.ToolTip _helpToolTip;
    }
}
