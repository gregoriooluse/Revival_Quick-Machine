namespace QuickMotorV2
{
    partial class Filter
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
            this.mTxtLastPoints = new System.Windows.Forms.TextBox();
            this.mChkLastPoints = new System.Windows.Forms.CheckBox();
            this.mChkFilterSize = new System.Windows.Forms.CheckBox();
            this.mChkFilterIncreasing = new System.Windows.Forms.CheckBox();
            this.mTxtFilterSize = new System.Windows.Forms.TextBox();
            this.mCmbFilterSize = new System.Windows.Forms.ComboBox();
            this.mCmbFilterIncreasing = new System.Windows.Forms.ComboBox();
            this.mChkFilterOn = new System.Windows.Forms.CheckBox();
            this.mCmbFileter = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // mTxtLastPoints
            // 
            this.mTxtLastPoints.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mTxtLastPoints.Location = new System.Drawing.Point(130, 101);
            this.mTxtLastPoints.Name = "mTxtLastPoints";
            this.mTxtLastPoints.Size = new System.Drawing.Size(102, 20);
            this.mTxtLastPoints.TabIndex = 8;
            this.mTxtLastPoints.TextChanged += new System.EventHandler(this.mTxtLastPoints_TextChanged);
            // 
            // mChkLastPoints
            // 
            this.mChkLastPoints.AutoSize = true;
            this.mChkLastPoints.Location = new System.Drawing.Point(3, 104);
            this.mChkLastPoints.Name = "mChkLastPoints";
            this.mChkLastPoints.Size = new System.Drawing.Size(121, 17);
            this.mChkLastPoints.TabIndex = 7;
            this.mChkLastPoints.Text = "Ignore Last # Points";
            this.mChkLastPoints.UseVisualStyleBackColor = true;
            this.mChkLastPoints.CheckedChanged += new System.EventHandler(this.mChkLastPoints_CheckedChanged);
            // 
            // mChkFilterSize
            // 
            this.mChkFilterSize.AutoSize = true;
            this.mChkFilterSize.Location = new System.Drawing.Point(3, 59);
            this.mChkFilterSize.Name = "mChkFilterSize";
            this.mChkFilterSize.Size = new System.Drawing.Size(47, 17);
            this.mChkFilterSize.TabIndex = 4;
            this.mChkFilterSize.Text = "Only";
            this.mChkFilterSize.UseVisualStyleBackColor = true;
            this.mChkFilterSize.CheckedChanged += new System.EventHandler(this.mChkFilterSize_CheckedChanged);
            // 
            // mChkFilterIncreasing
            // 
            this.mChkFilterIncreasing.AutoSize = true;
            this.mChkFilterIncreasing.Location = new System.Drawing.Point(3, 32);
            this.mChkFilterIncreasing.Name = "mChkFilterIncreasing";
            this.mChkFilterIncreasing.Size = new System.Drawing.Size(47, 17);
            this.mChkFilterIncreasing.TabIndex = 2;
            this.mChkFilterIncreasing.Text = "Only";
            this.mChkFilterIncreasing.UseVisualStyleBackColor = true;
            this.mChkFilterIncreasing.CheckedChanged += new System.EventHandler(this.mChkFilterIncreasing_CheckedChanged);
            // 
            // mTxtFilterSize
            // 
            this.mTxtFilterSize.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mTxtFilterSize.Location = new System.Drawing.Point(156, 57);
            this.mTxtFilterSize.Name = "mTxtFilterSize";
            this.mTxtFilterSize.Size = new System.Drawing.Size(102, 20);
            this.mTxtFilterSize.TabIndex = 6;
            this.mTxtFilterSize.TextChanged += new System.EventHandler(this.mTxtFilterSize_TextChanged);
            // 
            // mCmbFilterSize
            // 
            this.mCmbFilterSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbFilterSize.FormattingEnabled = true;
            this.mCmbFilterSize.Items.AddRange(new object[] {
            "<",
            "<=",
            ">",
            ">=",
            "="});
            this.mCmbFilterSize.Location = new System.Drawing.Point(74, 57);
            this.mCmbFilterSize.Name = "mCmbFilterSize";
            this.mCmbFilterSize.Size = new System.Drawing.Size(76, 21);
            this.mCmbFilterSize.TabIndex = 5;
            this.mCmbFilterSize.SelectedIndexChanged += new System.EventHandler(this.mCmbFilterSize_SelectedIndexChanged);
            // 
            // mCmbFilterIncreasing
            // 
            this.mCmbFilterIncreasing.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbFilterIncreasing.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbFilterIncreasing.FormattingEnabled = true;
            this.mCmbFilterIncreasing.Items.AddRange(new object[] {
            "Increasing",
            "Decreasing"});
            this.mCmbFilterIncreasing.Location = new System.Drawing.Point(74, 30);
            this.mCmbFilterIncreasing.Name = "mCmbFilterIncreasing";
            this.mCmbFilterIncreasing.Size = new System.Drawing.Size(184, 21);
            this.mCmbFilterIncreasing.TabIndex = 3;
            this.mCmbFilterIncreasing.SelectedIndexChanged += new System.EventHandler(this.mCmbFilterIncreasing_SelectedIndexChanged);
            // 
            // mChkFilterOn
            // 
            this.mChkFilterOn.AutoSize = true;
            this.mChkFilterOn.Location = new System.Drawing.Point(3, 3);
            this.mChkFilterOn.Name = "mChkFilterOn";
            this.mChkFilterOn.Size = new System.Drawing.Size(65, 17);
            this.mChkFilterOn.TabIndex = 0;
            this.mChkFilterOn.Text = "Filter On";
            this.mChkFilterOn.UseVisualStyleBackColor = true;
            this.mChkFilterOn.CheckedChanged += new System.EventHandler(this.mChkFilterOn_CheckedChanged);
            // 
            // mCmbFileter
            // 
            this.mCmbFileter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.mCmbFileter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mCmbFileter.FormattingEnabled = true;
            this.mCmbFileter.Location = new System.Drawing.Point(74, 3);
            this.mCmbFileter.Name = "mCmbFileter";
            this.mCmbFileter.Size = new System.Drawing.Size(184, 21);
            this.mCmbFileter.TabIndex = 1;
            this.mCmbFileter.SelectedIndexChanged += new System.EventHandler(this.mCmbFileter_SelectedIndexChanged);
            // 
            // Filter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.mTxtLastPoints);
            this.Controls.Add(this.mChkLastPoints);
            this.Controls.Add(this.mChkFilterSize);
            this.Controls.Add(this.mChkFilterIncreasing);
            this.Controls.Add(this.mTxtFilterSize);
            this.Controls.Add(this.mCmbFilterSize);
            this.Controls.Add(this.mCmbFilterIncreasing);
            this.Controls.Add(this.mChkFilterOn);
            this.Controls.Add(this.mCmbFileter);
            this.Name = "Filter";
            this.Size = new System.Drawing.Size(263, 138);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox mTxtLastPoints;
        private System.Windows.Forms.CheckBox mChkLastPoints;
        private System.Windows.Forms.CheckBox mChkFilterSize;
        private System.Windows.Forms.CheckBox mChkFilterIncreasing;
        private System.Windows.Forms.TextBox mTxtFilterSize;
        private System.Windows.Forms.ComboBox mCmbFilterSize;
        private System.Windows.Forms.ComboBox mCmbFilterIncreasing;
        private System.Windows.Forms.CheckBox mChkFilterOn;
        private System.Windows.Forms.ComboBox mCmbFileter;

    }
}
