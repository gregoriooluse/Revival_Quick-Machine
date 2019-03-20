using System;
using System.IO;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class OpenFile : UserControl
    {
        private string _helpText;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenFile"/> class.
        /// </summary>
        public OpenFile()
        {
            InitializeComponent();
        }

        public string HelpText
        {
            get { return _helpText; }
            set
            {
                _helpText = value;
                _helpToolTip.SetToolTip(_lblFileName, value);
            }
        }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        public string Label
        {
            get { return _lblFileName.Text; }
            set { _lblFileName.Text = value; }
        }

        /// <summary>
        /// Gets or sets the default file.
        /// </summary>
        /// <value>
        /// The default file.
        /// </value>
        public string DefaultFile
        {
            get { return _txtFileName.Text; }
            set { _txtFileName.Text = value; }
        }

        /// <summary>
        /// Gets the name of the file.
        /// </summary>
        /// <value>
        /// The name of the file.
        /// </value>
        public string FileName
        {
            get { return Validate() ? _txtFileName.Text : string.Empty; }
            set 
            { _txtFileName.Text = value; }
        }

        /// <summary>
        /// Handles the Click event of the _btnBrowse control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void _btnBrowse_Click(object sender, EventArgs e)
        {
            using (var file = new SaveFileDialog())
            {
                file.InitialDirectory = _txtFileName.Text;

                DialogResult results = file.ShowDialog();

                if (results == DialogResult.OK)
                    _txtFileName.Text = file.FileName;
            }
        }

        public new bool Validate()
        {
            if (!_txtFileName.Text.Contains("\\"))
                return false;
            
            string directory = _txtFileName.Text.Remove(_txtFileName.Text.LastIndexOf('\\'));

            if (!Directory.Exists(directory))
            {
                _errorProvider.SetError(_txtFileName, "Folder does not exist");
                return false;
            }

            _errorProvider.SetError(_txtFileName, string.Empty);
            return true;
        }
    }
}