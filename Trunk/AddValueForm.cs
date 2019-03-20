using System;
using System.Globalization;
using System.Windows.Forms;

namespace QuickMotorV2
{
    /// <summary>
    /// AddValueForm
    /// 
    /// This form allows a user to find a specific value within the data.
    /// The user first chooses a speed (min, max, avg, all, or a number)
    /// This will narrow down the data to a specific speed run (or all the 
    /// speeds if all is selected).  The user then selects column of data to
    /// filter the speed run, and then a value to filter on.  With all of
    /// these options selected this will narrow down the data to a single row,
    /// and the user selects the data to output from that row.
    /// 
    /// For example if: speed = "All", filterData = "torque", filterValue = "40",
    /// and finalData = "Efficiency" then all the data is search for the torque that
    /// is closest to 40 and then the efficiency at the that point is returned.
    /// </summary>
    public partial class AddValueForm : Form
    {
        #region Private Data

        /// <summary>
        /// Object to hold all the information entered into this form
        /// </summary>
        private readonly MyValue _value;

        private readonly bool _is3D;

        #endregion

        #region Constructors

        /// <summary>
        /// Constructor
        /// Fills the mCmbData and mCmbFilter with data.ValidDataNames.
        /// </summary>
        /// <param name="data">The data.</param>
        public AddValueForm(MyData data)
        {
            InitializeComponent();

            _value = new MyValue(data, data.Is3D);
            _is3D = data.Is3D;

            mCmbData.Items.AddRange(data.ValidDataNames);
            mCmbFilterData.Items.AddRange(data.ValidDataNames);

            mCmbSpeed.SelectedItem = "All";
        }

        #endregion
        
        /// <summary>
        /// _BtnView_Click
        /// This event handler is called when the view button is pressed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void _BtnView_Click(object sender, EventArgs e)
        {
            try
            {
                mTxtValue.Text = _value.SetValue(mCmbSpeed.Text, mCmbFilterData.Text, mCmbFilterValue.Text, mCmbData.Text).ToString(CultureInfo.InvariantCulture);
            }
            catch (ArgumentException exception)
            {

                MessageBox.Show(exception.Message, @"ERROR", MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
           
        }

        private void mBtnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AddValueForm_Load(object sender, EventArgs e)
        {
            mSpeedGroupBox.Enabled = _is3D;
        }
    }
}
