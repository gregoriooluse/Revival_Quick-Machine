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
    public partial class FLuxLinkageMaxMin : Form
    {
        public string FileLocation
        {
            get { return _file.FileName; }
            set { _file.DefaultFile = value; }
        }

        public string Output
        {
            get { return _txtOutput.Text; }
        }

        public FLuxLinkageMaxMin()
        {
            InitializeComponent();            
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
