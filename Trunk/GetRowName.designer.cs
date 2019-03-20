namespace QuickMotorV2
{
    partial class GetRowName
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
            this.mBtnOk = new System.Windows.Forms.Button();
            this.mBtnCancel = new System.Windows.Forms.Button();
            this.mLblRowName = new System.Windows.Forms.Label();
            this.mTxtRowName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // mBtnOk
            // 
            this.mBtnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnOk.Location = new System.Drawing.Point(170, 55);
            this.mBtnOk.Name = "mBtnOk";
            this.mBtnOk.Size = new System.Drawing.Size(75, 23);
            this.mBtnOk.TabIndex = 0;
            this.mBtnOk.Text = "OK";
            this.mBtnOk.UseVisualStyleBackColor = true;
            this.mBtnOk.Click += new System.EventHandler(this.mBtnOk_Click);
            // 
            // mBtnCancel
            // 
            this.mBtnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.mBtnCancel.Location = new System.Drawing.Point(89, 55);
            this.mBtnCancel.Name = "mBtnCancel";
            this.mBtnCancel.Size = new System.Drawing.Size(75, 23);
            this.mBtnCancel.TabIndex = 1;
            this.mBtnCancel.Text = "Cancel";
            this.mBtnCancel.UseVisualStyleBackColor = true;
            this.mBtnCancel.Click += new System.EventHandler(this.mBtnCancel_Click);
            // 
            // mLblRowName
            // 
            this.mLblRowName.AutoSize = true;
            this.mLblRowName.Location = new System.Drawing.Point(12, 25);
            this.mLblRowName.Name = "mLblRowName";
            this.mLblRowName.Size = new System.Drawing.Size(88, 13);
            this.mLblRowName.TabIndex = 2;
            this.mLblRowName.Text = "Enter Row Name";
            // 
            // mTxtRowName
            // 
            this.mTxtRowName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mTxtRowName.Location = new System.Drawing.Point(106, 22);
            this.mTxtRowName.Name = "mTxtRowName";
            this.mTxtRowName.Size = new System.Drawing.Size(137, 20);
            this.mTxtRowName.TabIndex = 3;
            // 
            // GetRowName
            // 
            this.AcceptButton = this.mBtnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.mBtnCancel;
            this.ClientSize = new System.Drawing.Size(257, 90);
            this.Controls.Add(this.mTxtRowName);
            this.Controls.Add(this.mLblRowName);
            this.Controls.Add(this.mBtnCancel);
            this.Controls.Add(this.mBtnOk);
            this.Name = "GetRowName";
            this.Text = "Row Name";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button mBtnOk;
        private System.Windows.Forms.Button mBtnCancel;
        private System.Windows.Forms.Label mLblRowName;
        private System.Windows.Forms.TextBox mTxtRowName;
    }
}