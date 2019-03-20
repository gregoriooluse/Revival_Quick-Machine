namespace QuickMotorV2
{
    partial class FileNotFound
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
            this.mLblFileNotFound = new System.Windows.Forms.Label();
            this.mBtnFind = new System.Windows.Forms.Button();
            this.mLblFileName = new System.Windows.Forms.Label();
            this.mBtnIgnore = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // mLblFileNotFound
            // 
            this.mLblFileNotFound.AutoSize = true;
            this.mLblFileNotFound.Location = new System.Drawing.Point(12, 23);
            this.mLblFileNotFound.Name = "mLblFileNotFound";
            this.mLblFileNotFound.Size = new System.Drawing.Size(184, 13);
            this.mLblFileNotFound.TabIndex = 0;
            this.mLblFileNotFound.Text = "Unable to Find File for Common Table";
            // 
            // mBtnFind
            // 
            this.mBtnFind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnFind.Location = new System.Drawing.Point(226, 80);
            this.mBtnFind.Name = "mBtnFind";
            this.mBtnFind.Size = new System.Drawing.Size(75, 23);
            this.mBtnFind.TabIndex = 1;
            this.mBtnFind.Text = "Find";
            this.mBtnFind.UseVisualStyleBackColor = true;
            this.mBtnFind.Click += new System.EventHandler(this.mBtnFind_Click);
            // 
            // mLblFileName
            // 
            this.mLblFileName.AutoSize = true;
            this.mLblFileName.Location = new System.Drawing.Point(12, 48);
            this.mLblFileName.Name = "mLblFileName";
            this.mLblFileName.Size = new System.Drawing.Size(35, 13);
            this.mLblFileName.TabIndex = 2;
            this.mLblFileName.Text = "label1";
            // 
            // mBtnIgnore
            // 
            this.mBtnIgnore.Location = new System.Drawing.Point(145, 80);
            this.mBtnIgnore.Name = "mBtnIgnore";
            this.mBtnIgnore.Size = new System.Drawing.Size(75, 23);
            this.mBtnIgnore.TabIndex = 3;
            this.mBtnIgnore.Text = "Ignore";
            this.mBtnIgnore.UseVisualStyleBackColor = true;
            this.mBtnIgnore.Click += new System.EventHandler(this.mBtnIgnore_Click);
            // 
            // FileNotFound
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(313, 115);
            this.Controls.Add(this.mBtnIgnore);
            this.Controls.Add(this.mLblFileName);
            this.Controls.Add(this.mBtnFind);
            this.Controls.Add(this.mLblFileNotFound);
            this.Name = "FileNotFound";
            this.Text = "File Not Found";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label mLblFileNotFound;
        private System.Windows.Forms.Button mBtnFind;
        private System.Windows.Forms.Label mLblFileName;
        private System.Windows.Forms.Button mBtnIgnore;
    }
}