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
    public partial class GetRowName : Form
    {
        private string mRowName;

        public string RowName
        {
            get { return mRowName; }
            set { mRowName = value; }
        }

        public GetRowName()
        {
            InitializeComponent();
        }

        private void mBtnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;

            RowName = mTxtRowName.Text;
            Close();
        }

        private void mBtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;

            RowName = string.Empty;
            Close();
        }
    }
}
