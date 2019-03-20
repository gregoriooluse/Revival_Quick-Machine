namespace QuickMotorV2
{
    partial class FolderFilesUserControl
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
            this._baseTableLayoutPannel = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this._femmProgramFile = new QuickMotorV2.OpenFile();
            this._solutionFolderGroupBox = new System.Windows.Forms.GroupBox();
            this._solutionOpenFolder = new QuickMotorV2.OpenFolder();
            this._resultsGroupBox = new System.Windows.Forms.GroupBox();
            this._resultsOpenFolder = new QuickMotorV2.OpenFolder();
            this._combinedResultsFile = new System.Windows.Forms.GroupBox();
            this._combinedResultsOpenFile = new QuickMotorV2.OpenFile();
            this._resultsFolderGroupBox = new System.Windows.Forms.GroupBox();
            this._scriptOpenFolder = new QuickMotorV2.OpenFolder();
            this._transSolFileGroupBox = new System.Windows.Forms.GroupBox();
            this._transientSolFile = new QuickMotorV2.OpenFile();
            this._baseTableLayoutPannel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this._solutionFolderGroupBox.SuspendLayout();
            this._resultsGroupBox.SuspendLayout();
            this._combinedResultsFile.SuspendLayout();
            this._resultsFolderGroupBox.SuspendLayout();
            this._transSolFileGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // _baseTableLayoutPannel
            // 
            this._baseTableLayoutPannel.ColumnCount = 1;
            this._baseTableLayoutPannel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._baseTableLayoutPannel.Controls.Add(this._solutionFolderGroupBox, 0, 0);
            this._baseTableLayoutPannel.Controls.Add(this._resultsGroupBox, 0, 2);
            this._baseTableLayoutPannel.Controls.Add(this._combinedResultsFile, 0, 3);
            this._baseTableLayoutPannel.Controls.Add(this._resultsFolderGroupBox, 0, 1);
            this._baseTableLayoutPannel.Controls.Add(this._transSolFileGroupBox, 0, 4);
            this._baseTableLayoutPannel.Controls.Add(this.groupBox1, 0, 5);
            this._baseTableLayoutPannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._baseTableLayoutPannel.Location = new System.Drawing.Point(0, 0);
            this._baseTableLayoutPannel.Name = "_baseTableLayoutPannel";
            this._baseTableLayoutPannel.RowCount = 6;
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.01569F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.01569F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.01569F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.31769F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.31769F));
            this._baseTableLayoutPannel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.31754F));
            this._baseTableLayoutPannel.Size = new System.Drawing.Size(423, 386);
            this._baseTableLayoutPannel.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this._femmProgramFile);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 332);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(417, 51);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Femm Program File Path";
            // 
            // _femmProgramFile
            // 
            this._femmProgramFile.DefaultFile = "";
            this._femmProgramFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this._femmProgramFile.FileName = "";
            this._femmProgramFile.HelpText = null;
            this._femmProgramFile.Label = "File Name";
            this._femmProgramFile.Location = new System.Drawing.Point(3, 16);
            this._femmProgramFile.Name = "_femmProgramFile";
            this._femmProgramFile.Size = new System.Drawing.Size(411, 32);
            this._femmProgramFile.TabIndex = 0;
            // 
            // _solutionFolderGroupBox
            // 
            this._solutionFolderGroupBox.Controls.Add(this._solutionOpenFolder);
            this._solutionFolderGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._solutionFolderGroupBox.Location = new System.Drawing.Point(3, 3);
            this._solutionFolderGroupBox.Name = "_solutionFolderGroupBox";
            this._solutionFolderGroupBox.Size = new System.Drawing.Size(417, 67);
            this._solutionFolderGroupBox.TabIndex = 5;
            this._solutionFolderGroupBox.TabStop = false;
            this._solutionFolderGroupBox.Text = "Femm Model Folder";
            // 
            // _solutionOpenFolder
            // 
            this._solutionOpenFolder.DefaultFileName = "";
            this._solutionOpenFolder.DefaultFolder = "";
            this._solutionOpenFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this._solutionOpenFolder.HelpTextFile = null;
            this._solutionOpenFolder.HelpTextFolder = null;
            this._solutionOpenFolder.Location = new System.Drawing.Point(3, 16);
            this._solutionOpenFolder.Name = "_solutionOpenFolder";
            this._solutionOpenFolder.Size = new System.Drawing.Size(411, 48);
            this._solutionOpenFolder.TabIndex = 0;
            // 
            // _resultsGroupBox
            // 
            this._resultsGroupBox.Controls.Add(this._resultsOpenFolder);
            this._resultsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._resultsGroupBox.Location = new System.Drawing.Point(3, 149);
            this._resultsGroupBox.Name = "_resultsGroupBox";
            this._resultsGroupBox.Size = new System.Drawing.Size(417, 67);
            this._resultsGroupBox.TabIndex = 2;
            this._resultsGroupBox.TabStop = false;
            this._resultsGroupBox.Text = "Results Folder";
            // 
            // _resultsOpenFolder
            // 
            this._resultsOpenFolder.DefaultFileName = "";
            this._resultsOpenFolder.DefaultFolder = "";
            this._resultsOpenFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this._resultsOpenFolder.HelpTextFile = null;
            this._resultsOpenFolder.HelpTextFolder = null;
            this._resultsOpenFolder.Location = new System.Drawing.Point(3, 16);
            this._resultsOpenFolder.Name = "_resultsOpenFolder";
            this._resultsOpenFolder.Size = new System.Drawing.Size(411, 48);
            this._resultsOpenFolder.TabIndex = 0;
            // 
            // _combinedResultsFile
            // 
            this._combinedResultsFile.Controls.Add(this._combinedResultsOpenFile);
            this._combinedResultsFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this._combinedResultsFile.Location = new System.Drawing.Point(3, 222);
            this._combinedResultsFile.Name = "_combinedResultsFile";
            this._combinedResultsFile.Size = new System.Drawing.Size(417, 49);
            this._combinedResultsFile.TabIndex = 3;
            this._combinedResultsFile.TabStop = false;
            this._combinedResultsFile.Text = "Combined Results File";
            // 
            // _combinedResultsOpenFile
            // 
            this._combinedResultsOpenFile.DefaultFile = "";
            this._combinedResultsOpenFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this._combinedResultsOpenFile.FileName = "";
            this._combinedResultsOpenFile.HelpText = null;
            this._combinedResultsOpenFile.Label = "File Name";
            this._combinedResultsOpenFile.Location = new System.Drawing.Point(3, 16);
            this._combinedResultsOpenFile.Name = "_combinedResultsOpenFile";
            this._combinedResultsOpenFile.Size = new System.Drawing.Size(411, 30);
            this._combinedResultsOpenFile.TabIndex = 0;
            // 
            // _resultsFolderGroupBox
            // 
            this._resultsFolderGroupBox.Controls.Add(this._scriptOpenFolder);
            this._resultsFolderGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._resultsFolderGroupBox.Location = new System.Drawing.Point(3, 76);
            this._resultsFolderGroupBox.Name = "_resultsFolderGroupBox";
            this._resultsFolderGroupBox.Size = new System.Drawing.Size(417, 67);
            this._resultsFolderGroupBox.TabIndex = 0;
            this._resultsFolderGroupBox.TabStop = false;
            this._resultsFolderGroupBox.Text = "Scripts Folder";
            // 
            // _scriptOpenFolder
            // 
            this._scriptOpenFolder.DefaultFileName = "";
            this._scriptOpenFolder.DefaultFolder = "";
            this._scriptOpenFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scriptOpenFolder.HelpTextFile = null;
            this._scriptOpenFolder.HelpTextFolder = null;
            this._scriptOpenFolder.Location = new System.Drawing.Point(3, 16);
            this._scriptOpenFolder.Name = "_scriptOpenFolder";
            this._scriptOpenFolder.Size = new System.Drawing.Size(411, 48);
            this._scriptOpenFolder.TabIndex = 0;
            // 
            // _transSolFileGroupBox
            // 
            this._transSolFileGroupBox.Controls.Add(this._transientSolFile);
            this._transSolFileGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._transSolFileGroupBox.Location = new System.Drawing.Point(3, 277);
            this._transSolFileGroupBox.Name = "_transSolFileGroupBox";
            this._transSolFileGroupBox.Size = new System.Drawing.Size(417, 49);
            this._transSolFileGroupBox.TabIndex = 7;
            this._transSolFileGroupBox.TabStop = false;
            this._transSolFileGroupBox.Text = "Transient Solution File Path";
            // 
            // _transientSolFile
            // 
            this._transientSolFile.DefaultFile = "";
            this._transientSolFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this._transientSolFile.FileName = "";
            this._transientSolFile.HelpText = null;
            this._transientSolFile.Label = "File Name";
            this._transientSolFile.Location = new System.Drawing.Point(3, 16);
            this._transientSolFile.Name = "_transientSolFile";
            this._transientSolFile.Size = new System.Drawing.Size(411, 30);
            this._transientSolFile.TabIndex = 0;
            // 
            // FolderFilesUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this._baseTableLayoutPannel);
            this.Name = "FolderFilesUserControl";
            this.Size = new System.Drawing.Size(423, 386);
            this._baseTableLayoutPannel.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this._solutionFolderGroupBox.ResumeLayout(false);
            this._resultsGroupBox.ResumeLayout(false);
            this._combinedResultsFile.ResumeLayout(false);
            this._resultsFolderGroupBox.ResumeLayout(false);
            this._transSolFileGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _baseTableLayoutPannel;
        private System.Windows.Forms.GroupBox groupBox1;
        private OpenFile _femmProgramFile;
        private System.Windows.Forms.GroupBox _solutionFolderGroupBox;
        private OpenFolder _solutionOpenFolder;
        private System.Windows.Forms.GroupBox _resultsGroupBox;
        private OpenFolder _resultsOpenFolder;
        private System.Windows.Forms.GroupBox _combinedResultsFile;
        private OpenFile _combinedResultsOpenFile;
        private System.Windows.Forms.GroupBox _resultsFolderGroupBox;
        private OpenFolder _scriptOpenFolder;
        private System.Windows.Forms.GroupBox _transSolFileGroupBox;
        private OpenFile _transientSolFile;
    }
}
