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
    public partial class LogForm : Form
    {
        public LogForm()
        {
            InitializeComponent();
        }

        public string Log
        {
            set { _txtLog.Text = value; }
        }

        private void _btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
