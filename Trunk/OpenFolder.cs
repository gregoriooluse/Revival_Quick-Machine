using System;
using System.IO;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class OpenFolder : UserControl
    {
        private string _helpTextFile;
        private string _helpTextFolder;

        public OpenFolder()
        {
            InitializeComponent();
        }

        public string HelpTextFolder
        {
            get { return _helpTextFolder; }
            set
            {
                _helpToolTip.SetToolTip(_lblFolderName, value);
                _helpTextFolder = value;
            }
        }

        public string HelpTextFile
        {
            get { return _helpTextFile; }
            set
            {
                _helpToolTip.SetToolTip(_lblStartFileName, value);
                _helpTextFile = value;
            }
        }


        /// <summary>
        /// Gets or sets the default folder.
        /// </summary>
        /// <value>
        /// The default folder.
        /// </value>
        public string DefaultFolder
        {
            set { _txtFileName.Text = value; }

            get
            {
                if (!Directory.Exists(_txtFileName.Text))
                {
                    _errorProvider.SetError(_txtFileName, "Unable to find director");
                    return string.Empty;
                }

                _errorProvider.SetError(_txtFileName, string.Empty);

                return _txtFileName.Text;
            }
        }

        /// <summary>
        /// Sets the default name of the file.
        /// </summary>
        /// <value>
        /// The default name of the file.
        /// </value>
        public string DefaultFileName
        {
            set { _txtStartFileName.Text = value; }
            get { return _txtStartFileName.Text; }
        }

        public string File
        {
            get
            {
                if (!Directory.Exists(_txtFileName.Text))
                {
                    _errorProvider.SetError(_txtFileName, "Unable to find director");
                    return string.Empty;
                }

                _errorProvider.SetError(_txtFileName, string.Empty);

                string file = _txtFileName.Text;

                if (!file.EndsWith("\\"))
                    file += "\\";

                if (_txtStartFileName.Text == string.Empty)
                {
                    _errorProvider.SetError(_txtStartFileName, "Please Enter File Name");
                    return string.Empty;
                }

                _errorProvider.SetError(_txtStartFileName, string.Empty);

                return file + _txtStartFileName.Text;
            }
        }

        public new bool Validate()
        {
            string directory = _txtFileName.Text.Remove(_txtFileName.Text.LastIndexOf('\\'));

            if (!Directory.Exists(directory))
            {
                _errorProvider.SetError(_txtFileName, "Folder does not exist");
                return false;
            }

            _errorProvider.SetError(_txtFileName, string.Empty);

            return true;
        }

        /// <summary>
        /// Handles the Click event of the _btnBrowse control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void _btnBrowse_Click(object sender, EventArgs e)
        {
            using (var folder = new FolderBrowserDialog())
            {
                folder.SelectedPath = _txtFileName.Text;

                DialogResult results = folder.ShowDialog();

                if (results == DialogResult.OK)
                    _txtFileName.Text = folder.SelectedPath;
            }
        }
    }
}