namespace QuickMotorV2
{
    partial class InputControl <T>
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
            this._baseTableLayout = new System.Windows.Forms.TableLayoutPanel();
            this._lblUnits = new System.Windows.Forms.Label();
            this.LblInputName = new System.Windows.Forms.Label();
            this._txtValue = new System.Windows.Forms.TextBox();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this._helpToolTip = new System.Windows.Forms.ToolTip(this.components);
            this._baseTableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // _baseTableLayout
            // 
            this._baseTableLayout.ColumnCount = 4;
            this._baseTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this._baseTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this._baseTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this._baseTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this._baseTableLayout.Controls.Add(this._lblUnits, 3, 0);
            this._baseTableLayout.Controls.Add(this.LblInputName, 1, 0);
            this._baseTableLayout.Controls.Add(this._txtValue, 2, 0);
            this._baseTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._baseTableLayout.Location = new System.Drawing.Point(0, 0);
            this._baseTableLayout.Name = "_baseTableLayout";
            this._baseTableLayout.RowCount = 1;
            this._baseTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._baseTableLayout.Size = new System.Drawing.Size(519, 32);
            this._baseTableLayout.TabIndex = 0;
            // 
            // _lblUnits
            // 
            this._lblUnits.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._lblUnits.AutoSize = true;
            this._lblUnits.Location = new System.Drawing.Point(516, 0);
            this._lblUnits.Name = "_lblUnits";
            this._lblUnits.Size = new System.Drawing.Size(0, 32);
            this._lblUnits.TabIndex = 0;
            this._lblUnits.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblInputName
            // 
            this.LblInputName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.LblInputName.AutoSize = true;
            this.LblInputName.Location = new System.Drawing.Point(31, 0);
            this.LblInputName.Name = "LblInputName";
            this.LblInputName.Size = new System.Drawing.Size(29, 32);
            this.LblInputName.TabIndex = 1;
            this.LblInputName.Text = "label";
            this.LblInputName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _txtValue
            // 
            this._txtValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtValue.Location = new System.Drawing.Point(251, 6);
            this._txtValue.Name = "_txtValue";
            this._txtValue.Size = new System.Drawing.Size(190, 20);
            this._txtValue.TabIndex = 2;
            this._txtValue.TextChanged += new System.EventHandler(this.TxtValueTextChanged);
            this._txtValue.Validating += new System.ComponentModel.CancelEventHandler(this.TxtValueValidating);
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // _helpToolTip
            // 
            this._helpToolTip.OwnerDraw = true;
            this._helpToolTip.Draw += new System.Windows.Forms.DrawToolTipEventHandler(this.HelpToolTipDraw);
            // 
            // InputControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._baseTableLayout);
            this.Name = "InputControl";
            this.Size = new System.Drawing.Size(519, 32);
            this._baseTableLayout.ResumeLayout(false);
            this._baseTableLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label _lblUnits;
        protected System.Windows.Forms.TextBox _txtValue;
        protected System.Windows.Forms.ErrorProvider _errorProvider;
        protected System.Windows.Forms.TableLayoutPanel _baseTableLayout;
        protected System.Windows.Forms.Label LblInputName;
        private System.Windows.Forms.ToolTip _helpToolTip;
    }
}
