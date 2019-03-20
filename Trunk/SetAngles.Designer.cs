namespace QuickMotorV2
{
    partial class SetAngles <T>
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
            this._angleDataGridView = new System.Windows.Forms.DataGridView();
            this._objectDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._angleDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._btnOk = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this._angleDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // _angleDataGridView
            // 
            this._angleDataGridView.AllowUserToAddRows = false;
            this._angleDataGridView.AllowUserToDeleteRows = false;
            this._angleDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._angleDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._angleDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._objectDataGridViewColumn,
            this._angleDataGridViewColumn});
            this._angleDataGridView.Location = new System.Drawing.Point(12, 12);
            this._angleDataGridView.Name = "_angleDataGridView";
            this._angleDataGridView.Size = new System.Drawing.Size(351, 372);
            this._angleDataGridView.TabIndex = 0;
            this._angleDataGridView.Validating += new System.ComponentModel.CancelEventHandler(this.AngleDataGridViewValidating);
            // 
            // _objectDataGridViewColumn
            // 
            this._objectDataGridViewColumn.HeaderText = "Column1";
            this._objectDataGridViewColumn.Name = "_objectDataGridViewColumn";
            this._objectDataGridViewColumn.Width = 150;
            // 
            // _angleDataGridViewColumn
            // 
            this._angleDataGridViewColumn.HeaderText = "Angle";
            this._angleDataGridViewColumn.Name = "_angleDataGridViewColumn";
            this._angleDataGridViewColumn.Width = 150;
            // 
            // _btnOk
            // 
            this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOk.Location = new System.Drawing.Point(288, 390);
            this._btnOk.Name = "_btnOk";
            this._btnOk.Size = new System.Drawing.Size(75, 23);
            this._btnOk.TabIndex = 1;
            this._btnOk.Text = "OK";
            this._btnOk.UseVisualStyleBackColor = true;
            this._btnOk.Click += new System.EventHandler(this.BtnOkClick);
            // 
            // _btnCancel
            // 
            this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.Location = new System.Drawing.Point(207, 390);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(75, 23);
            this._btnCancel.TabIndex = 2;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseVisualStyleBackColor = true;
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // SetAngles
            // 
            this.AcceptButton = this._btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(383, 425);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnOk);
            this.Controls.Add(this._angleDataGridView);
            this.Name = "SetAngles";
            this.Text = "Set Angles";
            ((System.ComponentModel.ISupportInitialize)(this._angleDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView _angleDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn _objectDataGridViewColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn _angleDataGridViewColumn;
        private System.Windows.Forms.Button _btnOk;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.ErrorProvider _errorProvider;
    }
}