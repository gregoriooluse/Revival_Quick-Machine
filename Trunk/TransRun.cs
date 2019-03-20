using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class TransRun : Form
    {
        private TransSol sol;
        public TransRun(TransSol sol, DefaultFolderFiles folderFiles)
        {
            this.sol = sol;
            InitializeComponent();

            _solFile.DefaultFile = folderFiles.TransFile;
            foreach (Control control in _tableLayout.Controls)
            {
                ((IBindingInputInterface) control).BindingSource = sol;  
            }
        }

        private void _btnOk_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (var control in _tableLayout.Controls)
                   ((IBindingInputInterface)control).ValidateText();

                _solFile.Validate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            //sol.SolFile = _solFile.FileName;
            //sol.ShowAngle = _chkShowAngle.Checked;
            DialogResult = DialogResult.OK;
            
            Close();
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void _loadTorqueUserControl_Load(object sender, EventArgs e)
        {

        }
    }
}
