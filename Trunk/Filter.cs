using System;
using System.Windows.Forms;

namespace QuickMotorV2
{
    /// <summary>
    /// Filter
    /// 
    /// Is a user control that determines how the data is filtered
    /// this is used by the FilterData form and also the AddThreeDGraphForm
    /// </summary>
    public partial class Filter : UserControl
    {
        #region Private Data

        /// <summary>
        /// mDoFilterOn is a boolean that is set to <c>true</c>
        /// when the user checks the filter on check box
        /// </summary>
        private bool mDoFilterOn;

        /// <summary>
        /// mFilterOn is the name of the data column to do the
        /// filter on
        /// </summary>
        private string mFilterOn;

        /// <summary>
        /// mFilterIncreasing is an integer value that has
        /// three possibilities:
        /// 0 - do nothing
        /// 1 - only read data while <see cref="mFilterOn"/> is increasing
        /// 2 - only read data while <see cref="mFilterOn"/> is decreasing
        /// </summary>
        private int mFilterIncreasing;

        /// <summary>
        /// mFilterSize is an integer value that has 
        /// 6 possibilities
        /// 0 - do nothing
        /// 1 - only read data while mFilterOn is < mFileSizeNum
        /// 2 - only read data while mFilterOn is <= mFileSizeNum
        /// 3 - only read data while mFilterOn is > mFileSizeNum
        /// 4 - only read data while mFilterOn is >= mFileSizeNum
        /// 5 - only read data while mFilterOn is = mFileSizeNum
        /// </summary>
        private int mFilterSize;

        /// <summary>
        /// mFilterSizeNumber is used by <see cref="mFilterSize"/> to filter the data based on
        /// <see cref="mFilterOn"/>.
        /// </summary>
        private double mFilterSizeNumber;

        /// <summary>
        /// mIgnoreLastPoints defines the number points to ignore at the end
        /// of each speed run
        /// </summary>
        private int mIgnoreLastPoints;

        #endregion

        #region Public Properties

        /// <summary> 
        /// mDoFilterOn is a boolean that is set to <c>true</c>
        /// when the user checks the filter on check box
        /// Get
        /// </summary>
        public bool DoFilterOn
        {
            get
            {
                _SetFilter();
                return mDoFilterOn;
            }
        }

        /// <summary>
        /// mFilterOn is the name of the data column to do the
        /// filter on
        /// Get
        /// </summary>
        public string FilterOn
        {
            get
            {
                _SetFilter();
                return mFilterOn;
            }
        }

        /// <summary>
        /// mFilterIncreasing is an integer value that has
        /// three possibilities:
        /// 0 - do nothing
        /// 1 - only read data while <see cref="mFilterOn"/> is increasing
        /// 2 - only read data while <see cref="mFilterOn"/> is decreasing
        /// Get
        /// </summary>
        public int FilterIncreasing
        {
            get
            {
                _SetFilter();
                return mFilterIncreasing;
            }
        }

        /// <summary>
        /// mFilterSize is an integer value that has 
        /// 6 possibilities
        /// 0 - do nothing
        /// 1 - only read data while mFilterOn is < mFileSizeNum
        /// 2 - only read data while mFilterOn is <= mFileSizeNum
        /// 3 - only read data while mFilterOn is > mFileSizeNum
        /// 4 - only read data while mFilterOn is >= mFileSizeNum
        /// 5 - only read data while mFilterOn is = mFileSizeNum
        /// Get
        /// </summary>
        public int FilterSize
        {
            get
            {
                _SetFilter();
                return mFilterSize;
            }
        }

        /// <summary>
        /// mFilterSizeNumber is used by <see cref="mFilterSize"/> to filter the data based on
        /// Get
        /// <see cref="mFilterOn"/>.
        /// </summary>
        public double FilterSizeNumber
        {
            get
            {
                _SetFilter();
                return mFilterSizeNumber;
            }
        }

        /// <summary>
        /// mIgnoreLastPoints defines the number points to ignore at the end
        /// of each speed run
        /// Get
        /// </summary>
        public int IgnoreLastPoints
        {
            get
            {
                _SetFilter();
                return mIgnoreLastPoints;
            }
        }

        /// <summary>
        /// SetData
        /// Sets the items in the ComboBoxes
        /// </summary>
        public MyData SetData
        {
            set
            {
                mCmbFileter.Items.AddRange(value.ValidDataNames);
            }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Filter Constructor
        /// 
        /// </summary>
        public Filter()
        {
            InitializeComponent();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// _SetGraphFilter
        /// 
        /// This function sets the filter of the graph object by using the
        /// controls in the filter group box
        /// </summary>
        private void _SetFilter()
        {
            bool doFilterOn = mChkFilterOn.Checked;
            string filterOn = mCmbFileter.Text;
            int filterIncreasing = mCmbFilterIncreasing.SelectedIndex + 1;
            int filterSize = mCmbFilterSize.SelectedIndex + 1;
            int ignoreLastPoints = 0;
            double filterSizeNum = 0;

            if (doFilterOn && mChkFilterSize.Checked && !double.TryParse(mTxtFilterSize.Text, out filterSizeNum))
                throw new ArgumentException("Invalid Filter Size Number - " + mTxtFilterSize.Text);

            if (mChkLastPoints.Checked && !int.TryParse(mTxtLastPoints.Text, out ignoreLastPoints))
                throw new ArgumentException("Invalid Ignore Last Number of Points - " + mTxtLastPoints.Text);

            if (!doFilterOn || !mChkFilterIncreasing.Checked)
                filterIncreasing = 0;

            if (!doFilterOn || !mChkFilterSize.Checked)
            {
                filterSize = 0;
                filterSizeNum = 0;
            }

            if (!mChkLastPoints.Checked)
                ignoreLastPoints = 0;

            mDoFilterOn = doFilterOn;
            mFilterOn = filterOn;
            mFilterIncreasing = filterIncreasing;
            mFilterSize = filterSize;
            mFilterSizeNumber = filterSizeNum;
            mIgnoreLastPoints = ignoreLastPoints;
        }

        #endregion

        private void mChkFilterOn_CheckedChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }

        private void mChkFilterIncreasing_CheckedChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }

        private void mChkFilterSize_CheckedChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }

        private void mChkLastPoints_CheckedChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }

        private void mCmbFileter_SelectedIndexChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }

        private void mCmbFilterIncreasing_SelectedIndexChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }

        private void mCmbFilterSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }

        private void mTxtFilterSize_TextChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }

        private void mTxtLastPoints_TextChanged(object sender, EventArgs e)
        {
            QuickMotorV2.Events.FireFilterChanged(this, new EventArgs());
        }
    }
}
