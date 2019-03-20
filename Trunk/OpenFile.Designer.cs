using System.IO;

namespace QuickMotorV2
{
    partial class OpenFile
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
            this._lblFileName = new System.Windows.Forms.Label();
            this._txtFileName = new System.Windows.Forms.TextBox();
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
            this._baseTableLayoutPanel.Controls.Add(this._lblFileName, 0, 0);
            this._baseTableLayoutPanel.Controls.Add(this._txtFileName, 1, 0);
            this._baseTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._baseTableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this._baseTableLayoutPanel.Name = "_baseTableLayoutPanel";
            this._baseTableLayoutPanel.RowCount = 1;
            this._baseTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._baseTableLayoutPanel.Size = new System.Drawing.Size(518, 53);
            this._baseTableLayoutPanel.TabIndex = 0;
            // 
            // _btnBrowse
            // 
            this._btnBrowse.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this._btnBrowse.Location = new System.Drawing.Point(440, 15);
            this._btnBrowse.Name = "_btnBrowse";
            this._btnBrowse.Size = new System.Drawing.Size(75, 23);
            this._btnBrowse.TabIndex = 2;
            this._btnBrowse.Text = "Browse";
            this._btnBrowse.UseVisualStyleBackColor = true;
            this._btnBrowse.Click += new System.EventHandler(this._btnBrowse_Click);
            // 
            // _lblFileName
            // 
            this._lblFileName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._lblFileName.AutoSize = true;
            this._lblFileName.Location = new System.Drawing.Point(3, 20);
            this._lblFileName.Name = "_lblFileName";
            this._lblFileName.Size = new System.Drawing.Size(54, 13);
            this._lblFileName.TabIndex = 0;
            this._lblFileName.Text = "File Name";
            // 
            // _txtFileName
            // 
            this._txtFileName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtFileName.Location = new System.Drawing.Point(103, 16);
            this._txtFileName.Name = "_txtFileName";
            this._txtFileName.Size = new System.Drawing.Size(312, 20);
            this._txtFileName.TabIndex = 1;
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // OpenFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._baseTableLayoutPanel);
            this.Name = "OpenFile";
            this.Size = new System.Drawing.Size(518, 53);
            this._baseTableLayoutPanel.ResumeLayout(false);
            this._baseTableLayoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _baseTableLayoutPanel;
        private System.Windows.Forms.Button _btnBrowse;
        private System.Windows.Forms.Label _lblFileName;
        private System.Windows.Forms.TextBox _txtFileName;
        private System.Windows.Forms.ErrorProvider _errorProvider;
        private System.Windows.Forms.ToolTip _helpToolTip;
    }
}
