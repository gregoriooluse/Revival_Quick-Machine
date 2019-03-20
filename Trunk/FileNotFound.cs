// Test

using System;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class FileNotFound : Form
    {
        private string mFileName;
        
        public string FileName
        {
            get { return mFileName; }
        }

        public FileNotFound(string fileName)
        {
            InitializeComponent();

            mLblFileName.Text = fileName;
            mFileName = fileName;
        }

        private void mBtnFind_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    mFileName = dialog.FileName;
                    DialogResult = DialogResult.OK;

                    Close();
                }
            }
        }

        private void mBtnIgnore_Click(object sender, EventArgs e)
        {
            mFileName = "null";

            DialogResult = DialogResult.Ignore;
            
            Close();
        }
    }
}
