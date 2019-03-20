namespace QuickMotorV2
{
    partial class EnterTestNumber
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
            this.mLblEnterTestNumber = new System.Windows.Forms.Label();
            this.mTxtTestNumber = new System.Windows.Forms.TextBox();
            this.mBtnOk = new System.Windows.Forms.Button();
            this.mBtnCancel = new System.Windows.Forms.Button();
            this.mErrorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.mErrorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // mLblEnterTestNumber
            // 
            this.mLblEnterTestNumber.AutoSize = true;
            this.mLblEnterTestNumber.Location = new System.Drawing.Point(12, 31);
            this.mLblEnterTestNumber.Name = "mLblEnterTestNumber";
            this.mLblEnterTestNumber.Size = new System.Drawing.Size(96, 13);
            this.mLblEnterTestNumber.TabIndex = 0;
            this.mLblEnterTestNumber.Text = "Enter Test Number";
            // 
            // mTxtTestNumber
            // 
            this.mTxtTestNumber.Location = new System.Drawing.Point(114, 28);
            this.mTxtTestNumber.Name = "mTxtTestNumber";
            this.mTxtTestNumber.Size = new System.Drawing.Size(61, 20);
            this.mTxtTestNumber.TabIndex = 1;
            this.mTxtTestNumber.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.mTxtTestNumber_PreviewKeyDown);
            // 
            // mBtnOk
            // 
            this.mBtnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnOk.Location = new System.Drawing.Point(150, 64);
            this.mBtnOk.Name = "mBtnOk";
            this.mBtnOk.Size = new System.Drawing.Size(75, 23);
            this.mBtnOk.TabIndex = 2;
            this.mBtnOk.Text = "OK";
            this.mBtnOk.UseVisualStyleBackColor = true;
            this.mBtnOk.Click += new System.EventHandler(this.mBtnOk_Click);
            // 
            // mBtnCancel
            // 
            this.mBtnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.mBtnCancel.Location = new System.Drawing.Point(69, 64);
            this.mBtnCancel.Name = "mBtnCancel";
            this.mBtnCancel.Size = new System.Drawing.Size(75, 23);
            this.mBtnCancel.TabIndex = 3;
            this.mBtnCancel.Text = "Cancel";
            this.mBtnCancel.UseVisualStyleBackColor = true;
            this.mBtnCancel.Click += new System.EventHandler(this.mBtnCancel_Click);
            // 
            // mErrorProvider
            // 
            this.mErrorProvider.ContainerControl = this;
            // 
            // EnterTestNumber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(238, 99);
            this.Controls.Add(this.mBtnCancel);
            this.Controls.Add(this.mBtnOk);
            this.Controls.Add(this.mTxtTestNumber);
            this.Controls.Add(this.mLblEnterTestNumber);
            this.Name = "EnterTestNumber";
            this.Text = "Enter Test Number";
            ((System.ComponentModel.ISupportInitialize)(this.mErrorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label mLblEnterTestNumber;
        private System.Windows.Forms.TextBox mTxtTestNumber;
        private System.Windows.Forms.Button mBtnOk;
        private System.Windows.Forms.Button mBtnCancel;
        private System.Windows.Forms.ErrorProvider mErrorProvider;
    }
}