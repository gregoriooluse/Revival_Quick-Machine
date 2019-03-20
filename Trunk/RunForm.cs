using System;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class RunForm : Form
    {
        public RunForm(DefaultFolderFiles folderFiles, long numSimulations)
        {
            InitializeComponent();
            _folderFilesUserControl.FolderFiles = folderFiles;

            _lblNumSim.Text = "Number of Simulations = " + numSimulations;
        }

        public string ScriptFile
        {
            get { return _folderFilesUserControl.ScriptFile; }
        }

        public string ResultsFile
        {
            get { return _folderFilesUserControl.ResultsFile; }
        }

        public string SolutionsFile
        {
            get { return _folderFilesUserControl.SolutionsFile; }
        }

        public string CombinedResultsFile
        {
            get { return _folderFilesUserControl.CombinedResultsFile; }
        }

        public string FemmExe
        {
            get { return _folderFilesUserControl.FemmExe; }
        }

        public int NumProccesses
        {
            get
            {
                int temp;

                if (!int.TryParse(_txtNumFemmProcesses.Text, out temp))
                {
                    _errorProvider.SetError(_txtNumFemmProcesses, "Unable to parse number");
                    return 0;
                }

                return temp;
            }
        }

        private void _btnOk_Click(object sender, EventArgs e)
        {
            if (ResultsFile == string.Empty)
                return;

            if (SolutionsFile == string.Empty)
                return;

            if (ScriptFile == string.Empty)
                return;

            if (CombinedResultsFile == string.Empty)
                return;

            if (FemmExe == string.Empty)
                return;

            if (NumProccesses <= 0)
                return;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}