namespace QuickMotorV2
{
    partial class FluxLoadForm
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
            this._lblChooseFluxData = new System.Windows.Forms.Label();
            this._btnOk = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._phaseFluxDataGridView = new System.Windows.Forms.DataGridView();
            this._indexDataGridVeiwColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._headerDataGridViewColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this._phaseFluxDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // _lblChooseFluxData
            // 
            this._lblChooseFluxData.AutoSize = true;
            this._lblChooseFluxData.Location = new System.Drawing.Point(12, 23);
            this._lblChooseFluxData.Name = "_lblChooseFluxData";
            this._lblChooseFluxData.Size = new System.Drawing.Size(201, 13);
            this._lblChooseFluxData.TabIndex = 0;
            this._lblChooseFluxData.Text = "Please choose the corresponding header";
            // 
            // _btnOk
            // 
            this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOk.Location = new System.Drawing.Point(283, 227);
            this._btnOk.Name = "_btnOk";
            this._btnOk.Size = new System.Drawing.Size(75, 23);
            this._btnOk.TabIndex = 1;
            this._btnOk.Text = "OK";
            this._btnOk.UseVisualStyleBackColor = true;
            this._btnOk.Click += new System.EventHandler(this._btnOk_Click);
            // 
            // _btnCancel
            // 
            this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancel.Location = new System.Drawing.Point(202, 227);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(75, 23);
            this._btnCancel.TabIndex = 2;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseVisualStyleBackColor = true;
            this._btnCancel.Click += new System.EventHandler(this._btnCancel_Click);
            // 
            // _phaseFluxDataGridView
            // 
            this._phaseFluxDataGridView.AllowUserToAddRows = false;
            this._phaseFluxDataGridView.AllowUserToDeleteRows = false;
            this._phaseFluxDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._phaseFluxDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._phaseFluxDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._indexDataGridVeiwColumn,
            this._headerDataGridViewColumn});
            this._phaseFluxDataGridView.Location = new System.Drawing.Point(15, 50);
            this._phaseFluxDataGridView.Name = "_phaseFluxDataGridView";
            this._phaseFluxDataGridView.Size = new System.Drawing.Size(343, 162);
            this._phaseFluxDataGridView.TabIndex = 3;
            // 
            // _indexDataGridVeiwColumn
            // 
            this._indexDataGridVeiwColumn.HeaderText = "Index";
            this._indexDataGridVeiwColumn.Name = "_indexDataGridVeiwColumn";
            this._indexDataGridVeiwColumn.ReadOnly = true;
            // 
            // _headerDataGridViewColumn
            // 
            this._headerDataGridViewColumn.HeaderText = "Header";
            this._headerDataGridViewColumn.Name = "_headerDataGridViewColumn";
            this._headerDataGridViewColumn.Width = 200;
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // FluxLoadForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 262);
            this.Controls.Add(this._phaseFluxDataGridView);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnOk);
            this.Controls.Add(this._lblChooseFluxData);
            this.Name = "FluxLoadForm";
            this.Text = "Load Flux Data";
            ((System.ComponentModel.ISupportInitialize)(this._phaseFluxDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label _lblChooseFluxData;
        private System.Windows.Forms.Button _btnOk;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.DataGridView _phaseFluxDataGridView;
        private System.Windows.Forms.ErrorProvider _errorProvider;
        private System.Windows.Forms.DataGridViewTextBoxColumn _indexDataGridVeiwColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn _headerDataGridViewColumn;
    }
}