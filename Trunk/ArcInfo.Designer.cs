namespace QuickMotorV2
{
    partial class ArcInfo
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
            this._arclLengthInput = new QuickMotorV2.ButtonDoubleInputControl();
            this.SuspendLayout();
            // 
            // _arclLengthInput
            // 
            this._arclLengthInput.BindingName = "AngleDouble";
            this._arclLengthInput.BindingSource = null;
            this._arclLengthInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._arclLengthInput.EventType = QuickMotorV2.EventType.MotorInputChange;
            this._arclLengthInput.HelpPic = null;
            this._arclLengthInput.HelpText = null;
            this._arclLengthInput.InputName = "Angle";
            this._arclLengthInput.Location = new System.Drawing.Point(0, 0);
            this._arclLengthInput.Name = "_arclLengthInput";
            this._arclLengthInput.Priority = 0;
            this._arclLengthInput.Size = new System.Drawing.Size(292, 36);
            this._arclLengthInput.TabIndex = 0;
            this._arclLengthInput.Units = "";
            this._arclLengthInput.Value = 0D;
            // 
            // ArcInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._arclLengthInput);
            this.Name = "ArcInfo";
            this.Size = new System.Drawing.Size(292, 36);
            this.ResumeLayout(false);

        }

        #endregion

        private ButtonDoubleInputControl _arclLengthInput;


    }
}
