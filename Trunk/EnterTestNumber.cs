using System;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class EnterTestNumber : Form
    {
        private int mTestNumber;

        public int TestNumber
        {
            get { return mTestNumber; }
        }

        public EnterTestNumber()
        {
            InitializeComponent();
        }

        private void mBtnOk_Click(object sender, EventArgs e)
        {
            if (!int.TryParse (mTxtTestNumber.Text, out mTestNumber) || mTestNumber < 0)
            {
                mErrorProvider.SetError(mTxtTestNumber, "Must enter an integer greater then or equal 0");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void mBtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void mTxtTestNumber_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
                mBtnOk_Click(this, new EventArgs());
        }
    }
}
