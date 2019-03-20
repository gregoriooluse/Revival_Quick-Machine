namespace QuickMotorV2
{
    partial class WindingDirectionInput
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
            this._baseTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this._lblUnits = new System.Windows.Forms.Label();
            this.LblInputName = new System.Windows.Forms.Label();
            this._cmbWindingDirection = new System.Windows.Forms.ComboBox();
            this._baseTableLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // _baseTableLayout
            // 
            this._baseTableLayout.ColumnCount = 4;
            this._baseTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this._baseTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._baseTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this._baseTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this._baseTableLayout.Controls.Add(this._lblUnits, 3, 0);
            this._baseTableLayout.Controls.Add(this.LblInputName, 1, 0);
            this._baseTableLayout.Controls.Add(this._cmbWindingDirection, 2, 0);
            this._baseTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._baseTableLayout.Location = new System.Drawing.Point(0, 0);
            this._baseTableLayout.Name = "_baseTableLayout";
            this._baseTableLayout.RowCount = 1;
            this._baseTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._baseTableLayout.Size = new System.Drawing.Size(635, 87);
            this._baseTableLayout.TabIndex = 2;
            // 
            // _lblUnits
            // 
            this._lblUnits.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._lblUnits.AutoSize = true;
            this._lblUnits.Location = new System.Drawing.Point(632, 0);
            this._lblUnits.Name = "_lblUnits";
            this._lblUnits.Size = new System.Drawing.Size(0, 87);
            this._lblUnits.TabIndex = 0;
            this._lblUnits.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblInputName
            // 
            this.LblInputName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.LblInputName.AutoSize = true;
            this.LblInputName.Location = new System.Drawing.Point(38, 0);
            this.LblInputName.Name = "LblInputName";
            this.LblInputName.Size = new System.Drawing.Size(35, 87);
            this.LblInputName.TabIndex = 1;
            this.LblInputName.Text = "label1";
            this.LblInputName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _cmbWindingDirection
            // 
            this._cmbWindingDirection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbWindingDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbWindingDirection.FormattingEnabled = true;
            this._cmbWindingDirection.Location = new System.Drawing.Point(443, 33);
            this._cmbWindingDirection.Name = "_cmbWindingDirection";
            this._cmbWindingDirection.Size = new System.Drawing.Size(154, 21);
            this._cmbWindingDirection.TabIndex = 2;
            this._cmbWindingDirection.SelectedIndexChanged += new System.EventHandler(this.CmbWindingPhaseSelectedIndexChanged);
            // 
            // WindingDirectionInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._baseTableLayout);
            this.Name = "WindingDirectionInput";
            this.Size = new System.Drawing.Size(635, 87);
            this._baseTableLayout.ResumeLayout(false);
            this._baseTableLayout.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        protected System.Windows.Forms.TableLayoutPanel _baseTableLayout;
        private System.Windows.Forms.Label _lblUnits;
        protected System.Windows.Forms.Label LblInputName;
        private System.Windows.Forms.ComboBox _cmbWindingDirection;
    }
}
