namespace QuickMotorV2
{
    partial class EditNetwork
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this._txtLearningRate = new System.Windows.Forms.TextBox();
            this._txtLearningMomentum = new System.Windows.Forms.TextBox();
            this._cmbActivationFunctionHidden = new System.Windows.Forms.ComboBox();
            this._cmbActivationFunctionOutput = new System.Windows.Forms.ComboBox();
            this._txtActSteepHidden = new System.Windows.Forms.TextBox();
            this._txtActSteepOutput = new System.Windows.Forms.TextBox();
            this._cmbStopFunction = new System.Windows.Forms.ComboBox();
            this._txtMaxIter = new System.Windows.Forms.TextBox();
            this._cmbTrainingAlgorithm = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.label14 = new System.Windows.Forms.Label();
            this._txtError = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this._txtMinOutput = new System.Windows.Forms.TextBox();
            this._txtMaxOutput = new System.Windows.Forms.TextBox();
            this._hiddenLayersDataGridView = new System.Windows.Forms.DataGridView();
            this._hiddenLayersDataGridViewColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this._txtMinInput = new System.Windows.Forms.TextBox();
            this._txtMaxInput = new System.Windows.Forms.TextBox();
            this._btnRetrain = new System.Windows.Forms.Button();
            this._btnOk = new System.Windows.Forms.Button();
            this._txtCancel = new System.Windows.Forms.Button();
            this._btnViewLog = new System.Windows.Forms.Button();
            this._btnPlot = new System.Windows.Forms.Button();
            this._errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._hiddenLayersDataGridView)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 154F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.label9, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this._txtLearningRate, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this._txtLearningMomentum, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this._cmbActivationFunctionHidden, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this._cmbActivationFunctionOutput, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this._txtActSteepHidden, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this._txtActSteepOutput, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this._cmbStopFunction, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this._txtMaxIter, 1, 7);
            this.tableLayoutPanel1.Controls.Add(this._cmbTrainingAlgorithm, 1, 8);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(436, 333);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Learning Rate";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 37);
            this.label2.TabIndex = 1;
            this.label2.Text = "Learning Momentum";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 74);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 37);
            this.label3.TabIndex = 2;
            this.label3.Text = "Activation Function Hidden";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(3, 111);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 37);
            this.label4.TabIndex = 3;
            this.label4.Text = "Activation Function Output";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 148);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(148, 37);
            this.label5.TabIndex = 4;
            this.label5.Text = "Activation Steepness Hidden";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Location = new System.Drawing.Point(3, 185);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(148, 37);
            this.label6.TabIndex = 5;
            this.label6.Text = "Activation Steepness Output";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Location = new System.Drawing.Point(3, 296);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(148, 37);
            this.label7.TabIndex = 6;
            this.label7.Text = "Training Algoirthm";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(3, 222);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(148, 37);
            this.label8.TabIndex = 7;
            this.label8.Text = "Stop Function";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Location = new System.Drawing.Point(3, 259);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(148, 37);
            this.label9.TabIndex = 8;
            this.label9.Text = "Maximum Iteration";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtLearningRate
            // 
            this._txtLearningRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtLearningRate.Location = new System.Drawing.Point(157, 8);
            this._txtLearningRate.Name = "_txtLearningRate";
            this._txtLearningRate.Size = new System.Drawing.Size(276, 20);
            this._txtLearningRate.TabIndex = 9;
            // 
            // _txtLearningMomentum
            // 
            this._txtLearningMomentum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtLearningMomentum.Location = new System.Drawing.Point(157, 45);
            this._txtLearningMomentum.Name = "_txtLearningMomentum";
            this._txtLearningMomentum.Size = new System.Drawing.Size(276, 20);
            this._txtLearningMomentum.TabIndex = 10;
            // 
            // _cmbActivationFunctionHidden
            // 
            this._cmbActivationFunctionHidden.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbActivationFunctionHidden.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbActivationFunctionHidden.FormattingEnabled = true;
            this._cmbActivationFunctionHidden.Items.AddRange(new object[] {
            "CosSymmetric",
            "Elliot",
            "ElliotSymmetric",
            "Gaussian",
            "GaussianStepwise",
            "GaussianSymmetric",
            "Linear",
            "LinearPiece",
            "LinearPieceSymmetric",
            "Sigmoid",
            "SigmoidSymmetric",
            "SigmoidSymmetricStepWise",
            "SinSymmetric",
            "Threshold",
            "ThresholdSymmetric"});
            this._cmbActivationFunctionHidden.Location = new System.Drawing.Point(157, 82);
            this._cmbActivationFunctionHidden.Name = "_cmbActivationFunctionHidden";
            this._cmbActivationFunctionHidden.Size = new System.Drawing.Size(276, 21);
            this._cmbActivationFunctionHidden.TabIndex = 11;
            // 
            // _cmbActivationFunctionOutput
            // 
            this._cmbActivationFunctionOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbActivationFunctionOutput.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbActivationFunctionOutput.FormattingEnabled = true;
            this._cmbActivationFunctionOutput.Items.AddRange(new object[] {
            "CosSymmetric",
            "Elliot",
            "ElliotSymmetric",
            "Gaussian",
            "GaussianStepwise",
            "GaussianSymmetric",
            "Linear",
            "LinearPiece",
            "LinearPieceSymmetric",
            "Sigmoid",
            "SigmoidSymmetric",
            "SigmoidSymmetricStepWise",
            "SinSymmetric",
            "Threshold",
            "ThresholdSymmetric"});
            this._cmbActivationFunctionOutput.Location = new System.Drawing.Point(157, 119);
            this._cmbActivationFunctionOutput.Name = "_cmbActivationFunctionOutput";
            this._cmbActivationFunctionOutput.Size = new System.Drawing.Size(276, 21);
            this._cmbActivationFunctionOutput.TabIndex = 12;
            // 
            // _txtActSteepHidden
            // 
            this._txtActSteepHidden.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtActSteepHidden.Location = new System.Drawing.Point(157, 156);
            this._txtActSteepHidden.Name = "_txtActSteepHidden";
            this._txtActSteepHidden.Size = new System.Drawing.Size(276, 20);
            this._txtActSteepHidden.TabIndex = 13;
            // 
            // _txtActSteepOutput
            // 
            this._txtActSteepOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtActSteepOutput.Location = new System.Drawing.Point(157, 193);
            this._txtActSteepOutput.Name = "_txtActSteepOutput";
            this._txtActSteepOutput.Size = new System.Drawing.Size(276, 20);
            this._txtActSteepOutput.TabIndex = 14;
            // 
            // _cmbStopFunction
            // 
            this._cmbStopFunction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbStopFunction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbStopFunction.FormattingEnabled = true;
            this._cmbStopFunction.Items.AddRange(new object[] {
            "MSE",
            "Bit"});
            this._cmbStopFunction.Location = new System.Drawing.Point(157, 230);
            this._cmbStopFunction.Name = "_cmbStopFunction";
            this._cmbStopFunction.Size = new System.Drawing.Size(276, 21);
            this._cmbStopFunction.TabIndex = 15;
            // 
            // _txtMaxIter
            // 
            this._txtMaxIter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMaxIter.Location = new System.Drawing.Point(157, 267);
            this._txtMaxIter.Name = "_txtMaxIter";
            this._txtMaxIter.Size = new System.Drawing.Size(276, 20);
            this._txtMaxIter.TabIndex = 16;
            // 
            // _cmbTrainingAlgorithm
            // 
            this._cmbTrainingAlgorithm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cmbTrainingAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbTrainingAlgorithm.FormattingEnabled = true;
            this._cmbTrainingAlgorithm.Items.AddRange(new object[] {
            "Batch",
            "Incremental",
            "QuickProp",
            "RProp"});
            this._cmbTrainingAlgorithm.Location = new System.Drawing.Point(157, 304);
            this._cmbTrainingAlgorithm.Name = "_cmbTrainingAlgorithm";
            this._cmbTrainingAlgorithm.Size = new System.Drawing.Size(276, 21);
            this._cmbTrainingAlgorithm.TabIndex = 17;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63.34776F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.65224F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 1, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(699, 339);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel6, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.groupBox2, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this._hiddenLayersDataGridView, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(445, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 4;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 87F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 89F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(251, 333);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 2;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.62869F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.37131F));
            this.tableLayoutPanel6.Controls.Add(this.label14, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this._txtError, 1, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(3, 280);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(245, 50);
            this.tableLayoutPanel6.TabIndex = 3;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Location = new System.Drawing.Point(3, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(51, 50);
            this.label14.TabIndex = 0;
            this.label14.Text = "Error";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtError
            // 
            this._txtError.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtError.Location = new System.Drawing.Point(60, 15);
            this._txtError.Name = "_txtError";
            this._txtError.Size = new System.Drawing.Size(182, 20);
            this._txtError.TabIndex = 2;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel5);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 191);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(245, 83);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Scale Output";
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.62869F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.37131F));
            this.tableLayoutPanel5.Controls.Add(this.label12, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.label13, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this._txtMinOutput, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this._txtMaxOutput, 1, 1);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 2;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(239, 64);
            this.tableLayoutPanel5.TabIndex = 0;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Location = new System.Drawing.Point(3, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(50, 32);
            this.label12.TabIndex = 0;
            this.label12.Text = "Min";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Location = new System.Drawing.Point(3, 32);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(50, 32);
            this.label13.TabIndex = 1;
            this.label13.Text = "Max";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtMinOutput
            // 
            this._txtMinOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMinOutput.Location = new System.Drawing.Point(59, 6);
            this._txtMinOutput.Name = "_txtMinOutput";
            this._txtMinOutput.Size = new System.Drawing.Size(177, 20);
            this._txtMinOutput.TabIndex = 2;
            // 
            // _txtMaxOutput
            // 
            this._txtMaxOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMaxOutput.Location = new System.Drawing.Point(59, 38);
            this._txtMaxOutput.Name = "_txtMaxOutput";
            this._txtMaxOutput.Size = new System.Drawing.Size(177, 20);
            this._txtMaxOutput.TabIndex = 3;
            // 
            // _hiddenLayersDataGridView
            // 
            this._hiddenLayersDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._hiddenLayersDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._hiddenLayersDataGridViewColumn});
            this._hiddenLayersDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this._hiddenLayersDataGridView.Location = new System.Drawing.Point(3, 3);
            this._hiddenLayersDataGridView.Name = "_hiddenLayersDataGridView";
            this._hiddenLayersDataGridView.Size = new System.Drawing.Size(245, 95);
            this._hiddenLayersDataGridView.TabIndex = 0;
            // 
            // _hiddenLayersDataGridViewColumn
            // 
            this._hiddenLayersDataGridViewColumn.HeaderText = "Hidden Layers";
            this._hiddenLayersDataGridViewColumn.Name = "_hiddenLayersDataGridViewColumn";
            this._hiddenLayersDataGridViewColumn.Width = 200;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel4);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 104);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(245, 81);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Scale Input";
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.62869F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.37131F));
            this.tableLayoutPanel4.Controls.Add(this.label10, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.label11, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this._txtMinInput, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this._txtMaxInput, 1, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(239, 62);
            this.tableLayoutPanel4.TabIndex = 0;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Location = new System.Drawing.Point(3, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(50, 31);
            this.label10.TabIndex = 0;
            this.label10.Text = "Min";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Location = new System.Drawing.Point(3, 31);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(50, 31);
            this.label11.TabIndex = 1;
            this.label11.Text = "Max";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _txtMinInput
            // 
            this._txtMinInput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMinInput.Location = new System.Drawing.Point(59, 5);
            this._txtMinInput.Name = "_txtMinInput";
            this._txtMinInput.Size = new System.Drawing.Size(177, 20);
            this._txtMinInput.TabIndex = 2;
            // 
            // _txtMaxInput
            // 
            this._txtMaxInput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._txtMaxInput.Location = new System.Drawing.Point(59, 36);
            this._txtMaxInput.Name = "_txtMaxInput";
            this._txtMaxInput.Size = new System.Drawing.Size(177, 20);
            this._txtMaxInput.TabIndex = 3;
            // 
            // _btnRetrain
            // 
            this._btnRetrain.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnRetrain.Location = new System.Drawing.Point(12, 357);
            this._btnRetrain.Name = "_btnRetrain";
            this._btnRetrain.Size = new System.Drawing.Size(75, 23);
            this._btnRetrain.TabIndex = 2;
            this._btnRetrain.Text = "Re-Train";
            this._btnRetrain.UseVisualStyleBackColor = true;
            this._btnRetrain.Click += new System.EventHandler(this._btnRetrain_Click);
            // 
            // _btnOk
            // 
            this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOk.Location = new System.Drawing.Point(636, 357);
            this._btnOk.Name = "_btnOk";
            this._btnOk.Size = new System.Drawing.Size(75, 23);
            this._btnOk.TabIndex = 3;
            this._btnOk.Text = "OK";
            this._btnOk.UseVisualStyleBackColor = true;
            this._btnOk.Click += new System.EventHandler(this._btnOk_Click);
            // 
            // _txtCancel
            // 
            this._txtCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._txtCancel.Location = new System.Drawing.Point(555, 357);
            this._txtCancel.Name = "_txtCancel";
            this._txtCancel.Size = new System.Drawing.Size(75, 23);
            this._txtCancel.TabIndex = 4;
            this._txtCancel.Text = "Cancel";
            this._txtCancel.UseVisualStyleBackColor = true;
            this._txtCancel.Click += new System.EventHandler(this._txtCancel_Click);
            // 
            // _btnViewLog
            // 
            this._btnViewLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnViewLog.Location = new System.Drawing.Point(93, 357);
            this._btnViewLog.Name = "_btnViewLog";
            this._btnViewLog.Size = new System.Drawing.Size(75, 23);
            this._btnViewLog.TabIndex = 5;
            this._btnViewLog.Text = "View Log";
            this._btnViewLog.UseVisualStyleBackColor = true;
            this._btnViewLog.Click += new System.EventHandler(this._btnViewLog_Click);
            // 
            // _btnPlot
            // 
            this._btnPlot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._btnPlot.Location = new System.Drawing.Point(174, 357);
            this._btnPlot.Name = "_btnPlot";
            this._btnPlot.Size = new System.Drawing.Size(75, 23);
            this._btnPlot.TabIndex = 6;
            this._btnPlot.Text = "Plot";
            this._btnPlot.UseVisualStyleBackColor = true;
            this._btnPlot.Click += new System.EventHandler(this._btnPlot_Click);
            // 
            // _errorProvider
            // 
            this._errorProvider.ContainerControl = this;
            // 
            // EditNetwork
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(723, 392);
            this.Controls.Add(this._btnPlot);
            this.Controls.Add(this._btnViewLog);
            this.Controls.Add(this._txtCancel);
            this.Controls.Add(this._btnOk);
            this.Controls.Add(this._btnRetrain);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "EditNetwork";
            this.Text = "Edit Network";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._hiddenLayersDataGridView)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._errorProvider)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox _txtLearningRate;
        private System.Windows.Forms.TextBox _txtLearningMomentum;
        private System.Windows.Forms.ComboBox _cmbActivationFunctionHidden;
        private System.Windows.Forms.ComboBox _cmbActivationFunctionOutput;
        private System.Windows.Forms.TextBox _txtActSteepHidden;
        private System.Windows.Forms.TextBox _txtActSteepOutput;
        private System.Windows.Forms.ComboBox _cmbStopFunction;
        private System.Windows.Forms.TextBox _txtMaxIter;
        private System.Windows.Forms.ComboBox _cmbTrainingAlgorithm;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox _txtError;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox _txtMinOutput;
        private System.Windows.Forms.TextBox _txtMaxOutput;
        private System.Windows.Forms.DataGridView _hiddenLayersDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn _hiddenLayersDataGridViewColumn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox _txtMinInput;
        private System.Windows.Forms.TextBox _txtMaxInput;
        private System.Windows.Forms.Button _btnRetrain;
        private System.Windows.Forms.Button _btnOk;
        private System.Windows.Forms.Button _txtCancel;
        private System.Windows.Forms.Button _btnViewLog;
        private System.Windows.Forms.Button _btnPlot;
        private System.Windows.Forms.ErrorProvider _errorProvider;
    }
}