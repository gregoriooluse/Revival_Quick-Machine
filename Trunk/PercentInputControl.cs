using System;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class PercentInputControl : ButtonDoubleInputControl
    {
        #region Private Data

        /// <summary>
        /// Percent checkbox
        /// </summary>
        private readonly CheckBox _chkPercent;

        /// <summary>
        /// Conversion factor - when not in percent mode
        /// </summary>
        private double _conversionFactor;

        /// <summary>
        /// Units when no in percent mode
        /// </summary>
        private string _units;

        #endregion

        #region Public Properties

        /// <summary>
        /// Sets the convert factor.
        /// </summary>
        /// <value>
        /// The convert factor.
        /// </value>
        public override double ConvertFactor
        {
            get { return _conversionFactor; }
            set
            {
                _conversionFactor = value;

                if (!_chkPercent.Checked)
                    base.ConvertFactor = value;
            }
        }

        /// <summary>
        /// Sets the units.
        /// </summary>
        /// <value>
        /// The units.
        /// </value>
        public override string Units
        {
            set
            {
                _units = value;

                if (!_chkPercent.Checked)
                    base.Units = value;
            }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="PercentInputControl"/> class.
        /// </summary>
        public PercentInputControl()
        {
            InitializeComponent();
            _chkPercent = new CheckBox();

            Load += PercentUserControlLoad;
        }

        #endregion

        #region Events

        /// <summary>
        /// Handles the CheckedChanged event of the _chkPercent control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="args">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void ChkPercentCheckedChanged(object sender, EventArgs args)
        {
            if (_chkPercent.Checked)
            {
                ConvertFact = 1;
                base.Units = "";

                // add percent to binding name
                BindingName += "Percent";
                SetBinding(BindingSource, BindingName);

                UpdateValueFromSource();
            }

            else
            {
                // remove Percent from binding name
                BindingName = BindingName.Remove(BindingName.LastIndexOf("Percent"));
                SetBinding(BindingSource, BindingName);

                ConvertFact = _conversionFactor;
                base.Units = _units;

                UpdateValueFromSource();
            }
        }

        /// <summary>
        /// Handles the Load event of the PercentUserControl control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="args">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void PercentUserControlLoad(object sender, EventArgs args)
        {
            _chkPercent.Checked = true;
            _chkPercent.Text = @"%";
            _chkPercent.Dock = DockStyle.Fill;
            _chkPercent.TabStop = false;

            _baseTableLayout.Controls.Add(_chkPercent);

            _chkPercent.CheckedChanged += ChkPercentCheckedChanged;

            _units = "cm";
            _conversionFactor = 1;
        }

        #endregion
    }
}