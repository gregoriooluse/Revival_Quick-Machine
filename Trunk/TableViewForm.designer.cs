namespace QuickMotorV2
{
    partial class TableViewForm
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
            this.mTableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.SuspendLayout();
            // 
            // mTableLayoutPanel1
            // 
            this.mTableLayoutPanel1.ColumnCount = 1;
            this.mTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mTableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.mTableLayoutPanel1.Name = "mTableLayoutPanel1";
            this.mTableLayoutPanel1.RowCount = 1;
            this.mTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.mTableLayoutPanel1.Size = new System.Drawing.Size(646, 278);
            this.mTableLayoutPanel1.TabIndex = 0;
            // 
            // TableViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(646, 278);
            this.Controls.Add(this.mTableLayoutPanel1);
            this.Name = "TableViewForm";
            this.Text = "TableViewForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mTableLayoutPanel1;
        private System.Windows.Forms.DataGridView mTable;

    }
}