using System;
using System.IO;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class DefaultFolderFilesForm : Form
    {
        public DefaultFolderFilesForm(DefaultFolderFiles folderFiles, bool cancel)
        {
            InitializeComponent();

            using (var reader = new StreamReader(Constants.DEFAULT_UNITS))
            {
                string units = reader.ReadLine().Trim();

                if (units == "in")
                    _rbtnIn.Checked = true;
            }

            _folderFilesUserControl.FolderFiles = folderFiles;
            _btnCancel.Enabled = cancel;
        }

        private void BtnOkClick(object sender, EventArgs e)
        {
            if (_folderFilesUserControl.Validate())
            {
                using (var writer = new StreamWriter(Constants.DEFAULT_FILE_FOLDER_NAME))
                {
                    writer.WriteLine(_folderFilesUserControl.SolutionFolder);
                    writer.WriteLine(_folderFilesUserControl.SoltionName);
                    writer.WriteLine(_folderFilesUserControl.ScriptFolder);
                    writer.WriteLine(_folderFilesUserControl.ScriptName);
                    writer.WriteLine(_folderFilesUserControl.ResultsFolder);
                    writer.WriteLine(_folderFilesUserControl.ResultsName);
                    writer.WriteLine(_folderFilesUserControl.CombinedResultsFile);
                    writer.WriteLine(_folderFilesUserControl.TransSolFile);
                    writer.WriteLine(_folderFilesUserControl.FemmExe);
                }

                if (_rbtnCM.Checked)
                {
                    using (var writer = new StreamWriter(Constants.DEFAULT_UNITS))
                        writer.WriteLine("cm");
                }

                else
                {
                    using (var writer = new StreamWriter(Constants.DEFAULT_UNITS))
                        writer.WriteLine("in");
                }


                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}