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
    /// <summary>
    /// FilterData 
    /// Is a form that allows the user to permanently filter the data
    /// </summary>
    public partial class FilterData : Form
    {
        #region Constructor

        /// <summary>
        /// _mData is the object that holds all the data from the file
        /// </summary>
        private MyData _mData;

        /// <summary>
        /// Constructor sets the user control data
        /// </summary>
        /// <param name="data"></param>
        public FilterData(MyData data)
        {
            InitializeComponent();
            mFilterUserControl.SetData = data;
            _mData = data;
        }

        #endregion

        /// <summary>
        /// _BtnOK_Click
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _BtnOK_Click(object sender, EventArgs e)
        {
            try
            {
                _mData.FilterData(mFilterUserControl.DoFilterOn, mFilterUserControl.FilterOn, mFilterUserControl.FilterIncreasing,
                          mFilterUserControl.FilterSize, mFilterUserControl.FilterSizeNumber, mFilterUserControl.IgnoreLastPoints);
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show("Error filtering data - " + exception.Message, "Error", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                return;
            }
        }
    }
}
