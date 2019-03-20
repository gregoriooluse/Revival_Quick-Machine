namespace QuickMotorV2
{
    partial class TransRun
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
            this._tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this._btnOk = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._chkShowAngle = new System.Windows.Forms.CheckBox();
            this._initialAngleVelocity = new QuickMotorV2.ButtonDoubleInputControl();
            this._rotorMassMomentUserInput = new QuickMotorV2.ButtonDoubleInputControl();
            this._frictionUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._initialAngleUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._resistanceUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._loadMassUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._endAngleUserInput = new QuickMotorV2.ButtonDoubleInputControl();
            this._loadTorqueUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._orderOfAproxUserControl = new QuickMotorV2.IntInputControl();
            this._timeStepUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._initVoltsUserInput = new QuickMotorV2.ButtonDoubleInputControl();
            this._endVoltsUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._incVoltUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._loadTorqueEndUserControl = new QuickMotorV2.ButtonDoubleInputControl();
            this._loadTorqueIncUserContorl = new QuickMotorV2.ButtonDoubleInputControl();
            this._solFile = new QuickMotorV2.OpenFile();
            this._tableLayout.SuspendLayout();
            this.SuspendLayout();
            // 
            // _tableLayout
            // 
            this._tableLayout.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._tableLayout.ColumnCount = 1;
            this._tableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tableLayout.Controls.Add(this._initialAngleVelocity, 0, 9);
            this._tableLayout.Controls.Add(this._rotorMassMomentUserInput, 0, 1);
            this._tableLayout.Controls.Add(this._frictionUserControl, 0, 0);
            this._tableLayout.Controls.Add(this._initialAngleUserControl, 0, 4);
            this._tableLayout.Controls.Add(this._resistanceUserControl, 0, 3);
            this._tableLayout.Controls.Add(this._loadMassUserControl, 0, 2);
            this._tableLayout.Controls.Add(this._endAngleUserInput, 0, 8);
            this._tableLayout.Controls.Add(this._loadTorqueUserControl, 0, 10);
            this._tableLayout.Controls.Add(this._orderOfAproxUserControl, 0, 13);
            this._tableLayout.Controls.Add(this._timeStepUserControl, 0, 14);
            this._tableLayout.Controls.Add(this._initVoltsUserInput, 0, 5);
            this._tableLayout.Controls.Add(this._endVoltsUserControl, 0, 6);
            this._tableLayout.Controls.Add(this._incVoltUserControl, 0, 7);
            this._tableLayout.Controls.Add(this._loadTorqueEndUserControl, 0, 11);
            this._tableLayout.Controls.Add(this._loadTorqueIncUserContorl, 0, 12);
            this._tableLayout.Location = new System.Drawing.Point(12, 12);
            this._tableLayout.Name = "_tableLayout";
            this._tableLayout.RowCount = 15;
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667041F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667041F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667041F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.664231F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.664231F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.667109F));
            this._tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.666441F));
            this._tableLayout.Size = new System.Drawing.Size(491, 439);
            this._tableLayout.TabIndex = 0;
            // 
            // _btnOk
            // 
            this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOk.Location = new System.Drawing.Point(428, 502);
            this._btnOk.Name = "_btnOk";
            this._btnOk.Size = new System.Drawing.Size(75, 23);
            this._btnOk.TabIndex = 3;
            this._btnOk.Text = "Run";
            this._btnOk.UseVisualStyleBackColor = true;
            this._btnOk.Click += new System.EventHandler(this._btnOk_Click);
            // 
            // _btnCancel
            // 
            this._btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.Location = new System.Drawing.Point(347, 502);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(75, 23);
            this._btnCancel.TabIndex = 4;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseVisualStyleBackColor = true;
            this._btnCancel.Click += new System.EventHandler(this._btnCancel_Click);
            // 
            // _chkShowAngle
            // 
            this._chkShowAngle.AutoSize = true;
            this._chkShowAngle.Location = new System.Drawing.Point(40, 506);
            this._chkShowAngle.Name = "_chkShowAngle";
            this._chkShowAngle.Size = new System.Drawing.Size(83, 17);
            this._chkShowAngle.TabIndex = 2;
            this._chkShowAngle.Text = "Show Angle";
            this._chkShowAngle.UseVisualStyleBackColor = true;
            // 
            // _initialAngleVelocity
            // 
            this._initialAngleVelocity.BindingName = "InitAngleVel";
            this._initialAngleVelocity.BindingSource = null;
            this._initialAngleVelocity.Dock = System.Windows.Forms.DockStyle.Fill;
            this._initialAngleVelocity.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._initialAngleVelocity.HelpPic = null;
            this._initialAngleVelocity.HelpText = null;
            this._initialAngleVelocity.InputName = "Initial Angular Velocity";
            this._initialAngleVelocity.Location = new System.Drawing.Point(3, 264);
            this._initialAngleVelocity.Name = "_initialAngleVelocity";
            this._initialAngleVelocity.Priority = 0;
            this._initialAngleVelocity.Size = new System.Drawing.Size(485, 23);
            this._initialAngleVelocity.TabIndex = 9;
            this._initialAngleVelocity.Units = "rad/sec";
            this._initialAngleVelocity.Value = 3D;
            // 
            // _rotorMassMomentUserInput
            // 
            this._rotorMassMomentUserInput.BindingName = "MMiRotor";
            this._rotorMassMomentUserInput.BindingSource = null;
            this._rotorMassMomentUserInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rotorMassMomentUserInput.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._rotorMassMomentUserInput.HelpPic = null;
            this._rotorMassMomentUserInput.HelpText = null;
            this._rotorMassMomentUserInput.InputName = "Mass Moment of Inertia of Rotor";
            this._rotorMassMomentUserInput.Location = new System.Drawing.Point(3, 32);
            this._rotorMassMomentUserInput.Name = "_rotorMassMomentUserInput";
            this._rotorMassMomentUserInput.Priority = 0;
            this._rotorMassMomentUserInput.Size = new System.Drawing.Size(485, 23);
            this._rotorMassMomentUserInput.TabIndex = 1;
            this._rotorMassMomentUserInput.Units = "kg*m^2";
            this._rotorMassMomentUserInput.Value = 0.000411D;
            // 
            // _frictionUserControl
            // 
            this._frictionUserControl.BindingName = "LinearFrictionCoe";
            this._frictionUserControl.BindingSource = null;
            this._frictionUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._frictionUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._frictionUserControl.HelpPic = null;
            this._frictionUserControl.HelpText = null;
            this._frictionUserControl.InputName = "Linear Friction Coefficient";
            this._frictionUserControl.Location = new System.Drawing.Point(3, 3);
            this._frictionUserControl.Name = "_frictionUserControl";
            this._frictionUserControl.Priority = 0;
            this._frictionUserControl.Size = new System.Drawing.Size(485, 23);
            this._frictionUserControl.TabIndex = 0;
            this._frictionUserControl.Units = "";
            this._frictionUserControl.Value = 0.001D;
            // 
            // _initialAngleUserControl
            // 
            this._initialAngleUserControl.BindingName = "InitAngle";
            this._initialAngleUserControl.BindingSource = null;
            this._initialAngleUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._initialAngleUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._initialAngleUserControl.HelpPic = null;
            this._initialAngleUserControl.HelpText = null;
            this._initialAngleUserControl.InputName = "Initial Angle";
            this._initialAngleUserControl.Location = new System.Drawing.Point(3, 119);
            this._initialAngleUserControl.Name = "_initialAngleUserControl";
            this._initialAngleUserControl.Priority = 0;
            this._initialAngleUserControl.Size = new System.Drawing.Size(485, 23);
            this._initialAngleUserControl.TabIndex = 4;
            this._initialAngleUserControl.Units = "rad";
            this._initialAngleUserControl.Value = 0D;
            // 
            // _resistanceUserControl
            // 
            this._resistanceUserControl.BindingName = "Resistance";
            this._resistanceUserControl.BindingSource = null;
            this._resistanceUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._resistanceUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._resistanceUserControl.HelpPic = null;
            this._resistanceUserControl.HelpText = null;
            this._resistanceUserControl.InputName = "Resistance";
            this._resistanceUserControl.Location = new System.Drawing.Point(3, 90);
            this._resistanceUserControl.Name = "_resistanceUserControl";
            this._resistanceUserControl.Priority = 0;
            this._resistanceUserControl.Size = new System.Drawing.Size(485, 23);
            this._resistanceUserControl.TabIndex = 3;
            this._resistanceUserControl.Units = "ohms";
            this._resistanceUserControl.Value = 0.1D;
            // 
            // _loadMassUserControl
            // 
            this._loadMassUserControl.BindingName = "MMiLoad";
            this._loadMassUserControl.BindingSource = null;
            this._loadMassUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._loadMassUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._loadMassUserControl.HelpPic = null;
            this._loadMassUserControl.HelpText = null;
            this._loadMassUserControl.InputName = "Mass Moment of Inertia of Load";
            this._loadMassUserControl.Location = new System.Drawing.Point(3, 61);
            this._loadMassUserControl.Name = "_loadMassUserControl";
            this._loadMassUserControl.Priority = 0;
            this._loadMassUserControl.Size = new System.Drawing.Size(485, 23);
            this._loadMassUserControl.TabIndex = 2;
            this._loadMassUserControl.Units = "kg*m^2";
            this._loadMassUserControl.Value = 0D;
            // 
            // _endAngleUserInput
            // 
            this._endAngleUserInput.BindingName = "SettleTime";
            this._endAngleUserInput.BindingSource = null;
            this._endAngleUserInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._endAngleUserInput.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._endAngleUserInput.HelpPic = null;
            this._endAngleUserInput.HelpText = null;
            this._endAngleUserInput.InputName = "Settle Time";
            this._endAngleUserInput.Location = new System.Drawing.Point(3, 235);
            this._endAngleUserInput.Name = "_endAngleUserInput";
            this._endAngleUserInput.Priority = 0;
            this._endAngleUserInput.Size = new System.Drawing.Size(485, 23);
            this._endAngleUserInput.TabIndex = 8;
            this._endAngleUserInput.Units = "sec";
            this._endAngleUserInput.Value = 1.5D;
            // 
            // _loadTorqueUserControl
            // 
            this._loadTorqueUserControl.BindingName = "LoadTorqueInit";
            this._loadTorqueUserControl.BindingSource = null;
            this._loadTorqueUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._loadTorqueUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._loadTorqueUserControl.HelpPic = null;
            this._loadTorqueUserControl.HelpText = null;
            this._loadTorqueUserControl.InputName = "Initial Load Torque";
            this._loadTorqueUserControl.Location = new System.Drawing.Point(3, 293);
            this._loadTorqueUserControl.Name = "_loadTorqueUserControl";
            this._loadTorqueUserControl.Priority = 0;
            this._loadTorqueUserControl.Size = new System.Drawing.Size(485, 23);
            this._loadTorqueUserControl.TabIndex = 10;
            this._loadTorqueUserControl.Units = "N*m";
            this._loadTorqueUserControl.Value = 0D;
            this._loadTorqueUserControl.Load += new System.EventHandler(this._loadTorqueUserControl_Load);
            // 
            // _orderOfAproxUserControl
            // 
            this._orderOfAproxUserControl.BindingName = "Order";
            this._orderOfAproxUserControl.BindingSource = null;
            this._orderOfAproxUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._orderOfAproxUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._orderOfAproxUserControl.HelpPic = null;
            this._orderOfAproxUserControl.HelpText = null;
            this._orderOfAproxUserControl.InputName = "Order of Approximation";
            this._orderOfAproxUserControl.Location = new System.Drawing.Point(3, 380);
            this._orderOfAproxUserControl.Name = "_orderOfAproxUserControl";
            this._orderOfAproxUserControl.Priority = 0;
            this._orderOfAproxUserControl.Size = new System.Drawing.Size(485, 23);
            this._orderOfAproxUserControl.TabIndex = 13;
            this._orderOfAproxUserControl.Units = "";
            this._orderOfAproxUserControl.Value = 1;
            // 
            // _timeStepUserControl
            // 
            this._timeStepUserControl.BindingName = "TimeStep";
            this._timeStepUserControl.BindingSource = null;
            this._timeStepUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._timeStepUserControl.EventType = QuickMotorV2.EventType.MotorInputChange;
            this._timeStepUserControl.HelpPic = null;
            this._timeStepUserControl.HelpText = null;
            this._timeStepUserControl.InputName = "Time Step";
            this._timeStepUserControl.Location = new System.Drawing.Point(3, 409);
            this._timeStepUserControl.Name = "_timeStepUserControl";
            this._timeStepUserControl.Priority = 0;
            this._timeStepUserControl.Size = new System.Drawing.Size(485, 27);
            this._timeStepUserControl.TabIndex = 14;
            this._timeStepUserControl.Units = "sec";
            this._timeStepUserControl.Value = 1E-05D;
            // 
            // _initVoltsUserInput
            // 
            this._initVoltsUserInput.BindingName = "InitVolts";
            this._initVoltsUserInput.BindingSource = null;
            this._initVoltsUserInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this._initVoltsUserInput.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._initVoltsUserInput.HelpPic = null;
            this._initVoltsUserInput.HelpText = null;
            this._initVoltsUserInput.InputName = "Initial Voltage";
            this._initVoltsUserInput.Location = new System.Drawing.Point(3, 148);
            this._initVoltsUserInput.Name = "_initVoltsUserInput";
            this._initVoltsUserInput.Priority = 0;
            this._initVoltsUserInput.Size = new System.Drawing.Size(485, 23);
            this._initVoltsUserInput.TabIndex = 5;
            this._initVoltsUserInput.Units = "V";
            this._initVoltsUserInput.Value = 10D;
            // 
            // _endVoltsUserControl
            // 
            this._endVoltsUserControl.BindingName = "EndVolts";
            this._endVoltsUserControl.BindingSource = null;
            this._endVoltsUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._endVoltsUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._endVoltsUserControl.HelpPic = null;
            this._endVoltsUserControl.HelpText = null;
            this._endVoltsUserControl.InputName = "End Voltage";
            this._endVoltsUserControl.Location = new System.Drawing.Point(3, 177);
            this._endVoltsUserControl.Name = "_endVoltsUserControl";
            this._endVoltsUserControl.Priority = 0;
            this._endVoltsUserControl.Size = new System.Drawing.Size(485, 23);
            this._endVoltsUserControl.TabIndex = 6;
            this._endVoltsUserControl.Units = "V";
            this._endVoltsUserControl.Value = 30D;
            // 
            // _incVoltUserControl
            // 
            this._incVoltUserControl.BindingName = "IncVolts";
            this._incVoltUserControl.BindingSource = null;
            this._incVoltUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._incVoltUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._incVoltUserControl.HelpPic = null;
            this._incVoltUserControl.HelpText = null;
            this._incVoltUserControl.InputName = "Increment Voltage";
            this._incVoltUserControl.Location = new System.Drawing.Point(3, 206);
            this._incVoltUserControl.Name = "_incVoltUserControl";
            this._incVoltUserControl.Priority = 0;
            this._incVoltUserControl.Size = new System.Drawing.Size(485, 23);
            this._incVoltUserControl.TabIndex = 7;
            this._incVoltUserControl.Units = "V";
            this._incVoltUserControl.Value = 0.5D;
            // 
            // _loadTorqueEndUserControl
            // 
            this._loadTorqueEndUserControl.BindingName = "LoadTorqueEnd";
            this._loadTorqueEndUserControl.BindingSource = null;
            this._loadTorqueEndUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._loadTorqueEndUserControl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._loadTorqueEndUserControl.HelpPic = null;
            this._loadTorqueEndUserControl.HelpText = null;
            this._loadTorqueEndUserControl.InputName = "End Load Torque";
            this._loadTorqueEndUserControl.Location = new System.Drawing.Point(3, 322);
            this._loadTorqueEndUserControl.Name = "_loadTorqueEndUserControl";
            this._loadTorqueEndUserControl.Priority = 0;
            this._loadTorqueEndUserControl.Size = new System.Drawing.Size(485, 23);
            this._loadTorqueEndUserControl.TabIndex = 11;
            this._loadTorqueEndUserControl.Units = "N*m";
            this._loadTorqueEndUserControl.Value = 10D;
            // 
            // _loadTorqueIncUserContorl
            // 
            this._loadTorqueIncUserContorl.BindingName = "LoadTorqueInc";
            this._loadTorqueIncUserContorl.BindingSource = null;
            this._loadTorqueIncUserContorl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._loadTorqueIncUserContorl.EventType = QuickMotorV2.EventType.ShapeInputChange;
            this._loadTorqueIncUserContorl.HelpPic = null;
            this._loadTorqueIncUserContorl.HelpText = null;
            this._loadTorqueIncUserContorl.InputName = "Increment Load Torque";
            this._loadTorqueIncUserContorl.Location = new System.Drawing.Point(3, 351);
            this._loadTorqueIncUserContorl.Name = "_loadTorqueIncUserContorl";
            this._loadTorqueIncUserContorl.Priority = 0;
            this._loadTorqueIncUserContorl.Size = new System.Drawing.Size(485, 23);
            this._loadTorqueIncUserContorl.TabIndex = 12;
            this._loadTorqueIncUserContorl.Units = "N*m";
            this._loadTorqueIncUserContorl.Value = 0.1D;
            // 
            // _solFile
            // 
            this._solFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this._solFile.DefaultFile = "";
            this._solFile.FileName = "";
            this._solFile.HelpText = null;
            this._solFile.Label = "File Name";
            this._solFile.Location = new System.Drawing.Point(40, 450);
            this._solFile.Name = "_solFile";
            this._solFile.Size = new System.Drawing.Size(463, 43);
            this._solFile.TabIndex = 1;
            // 
            // TransRun
            // 
            this.AcceptButton = this._btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(515, 537);
            this.Controls.Add(this._chkShowAngle);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnOk);
            this.Controls.Add(this._tableLayout);
            this.Controls.Add(this._solFile);
            this.Name = "TransRun";
            this.Text = "TransRun";
            this._tableLayout.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _tableLayout;
        private System.Windows.Forms.Button _btnOk;
        private System.Windows.Forms.Button _btnCancel;
        private ButtonDoubleInputControl _initialAngleVelocity;
        private ButtonDoubleInputControl _resistanceUserControl;
        private ButtonDoubleInputControl _rotorMassMomentUserInput;
        private ButtonDoubleInputControl _frictionUserControl;
        private ButtonDoubleInputControl _initialAngleUserControl;
        private ButtonDoubleInputControl _loadMassUserControl;
        private ButtonDoubleInputControl _endAngleUserInput;
        private ButtonDoubleInputControl _loadTorqueUserControl;
        private IntInputControl _orderOfAproxUserControl;
        private ButtonDoubleInputControl _timeStepUserControl;
        private ButtonDoubleInputControl _initVoltsUserInput;
        private ButtonDoubleInputControl _endVoltsUserControl;
        private ButtonDoubleInputControl _incVoltUserControl;
        private OpenFile _solFile;
        private System.Windows.Forms.CheckBox _chkShowAngle;
        private ButtonDoubleInputControl _loadTorqueEndUserControl;
        private ButtonDoubleInputControl _loadTorqueIncUserContorl;
    }
}