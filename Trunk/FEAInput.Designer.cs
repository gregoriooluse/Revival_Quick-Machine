namespace QuickMotorV2
{
    partial class FEAInput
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._lblMesh = new System.Windows.Forms.Label();
            this._txtMesh = new System.Windows.Forms.TextBox();
            this._cmbMaterial = new System.Windows.Forms.ComboBox();
            this._lblMaterial = new System.Windows.Forms.Label();
            this._helpToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this._lblMesh, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this._txtMesh, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this._cmbMaterial, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this._lblMaterial, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(368, 79);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // _lblMesh
            // 
            this._lblMesh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._lblMesh.AutoSize = true;
            this._lblMesh.Location = new System.Drawing.Point(3, 52);
            this._lblMesh.Name = "_lblMesh";
            this._lblMesh.Size = new System.Drawing.Size(64, 13);
            this._lblMesh.TabIndex = 2;
            this._lblMesh.Text = "Mesh";
            this._helpToolTip.SetToolTip(this._lblMesh, "Size of mesh, the larger the number the more coarse the mesh (set to -1 to automa" +
                    "tically size mesh). ");
            // 
            // _txtMesh
            // 
            this._txtMesh.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this._txtMesh.Location = new System.Drawing.Point(73, 49);
            this._txtMesh.Name = "_txtMesh";
            this._txtMesh.Size = new System.Drawing.Size(68, 20);
            this._txtMesh.TabIndex = 3;
            // 
            // _cmbMaterial
            // 
            this._cmbMaterial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbMaterial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbMaterial.FormattingEnabled = true;
            this._cmbMaterial.Location = new System.Drawing.Point(73, 9);
            this._cmbMaterial.Name = "_cmbMaterial";
            this._cmbMaterial.Size = new System.Drawing.Size(292, 21);
            this._cmbMaterial.TabIndex = 1;
            // 
            // _lblMaterial
            // 
            this._lblMaterial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._lblMaterial.AutoSize = true;
            this._lblMaterial.Location = new System.Drawing.Point(3, 13);
            this._lblMaterial.Name = "_lblMaterial";
            this._lblMaterial.Size = new System.Drawing.Size(64, 13);
            this._lblMaterial.TabIndex = 0;
            this._lblMaterial.Text = "Material";
            // 
            // FEAInput
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FEAInput";
            this.Size = new System.Drawing.Size(368, 79);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label _lblMesh;
        private System.Windows.Forms.Label _lblMaterial;
        private System.Windows.Forms.TextBox _txtMesh;
        private System.Windows.Forms.ComboBox _cmbMaterial;
        private System.Windows.Forms.ToolTip _helpToolTip;
    }
}
