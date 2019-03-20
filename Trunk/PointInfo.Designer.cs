namespace QuickMotorV2
{
    partial class PointInfo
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this._xInputControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._yInputControl = new QuickMotorV2.ButtonDoubleInputControl();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this._xInputControl, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this._yInputControl, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(277, 77);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // _xInputControl
            // 
            this._xInputControl.BindingName = "X";
            this._xInputControl.BindingSource = null;
            this._xInputControl.EventType = QuickMotorV2.EventType.MotorInputChange;
            this._xInputControl.HelpPic = null;
            this._xInputControl.HelpText = "X Coordinate";
            this._xInputControl.InputName = "X";
            this._xInputControl.Location = new System.Drawing.Point(3, 3);
            this._xInputControl.Name = "_xInputControl";
            this._xInputControl.Priority = 0;
            this._xInputControl.Size = new System.Drawing.Size(271, 32);
            this._xInputControl.TabIndex = 0;
            this._xInputControl.Units = "";
            this._xInputControl.Value = 0D;
            // 
            // _yInputControl
            // 
            this._yInputControl.BindingName = "Y";
            this._yInputControl.BindingSource = null;
            this._yInputControl.EventType = QuickMotorV2.EventType.MotorInputChange;
            this._yInputControl.HelpPic = null;
            this._yInputControl.HelpText = "Y Coordinate";
            this._yInputControl.InputName = "Y";
            this._yInputControl.Location = new System.Drawing.Point(3, 41);
            this._yInputControl.Name = "_yInputControl";
            this._yInputControl.Priority = 0;
            this._yInputControl.Size = new System.Drawing.Size(271, 33);
            this._yInputControl.TabIndex = 1;
            this._yInputControl.Units = "";
            this._yInputControl.Value = 0D;
            // 
            // PointInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "PointInfo";
            this.Size = new System.Drawing.Size(277, 77);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private ButtonDoubleInputControl _xInputControl;
        private ButtonDoubleInputControl _yInputControl;

    }
}
