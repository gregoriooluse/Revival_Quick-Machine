using System;
using System.ComponentModel;

namespace QuickMotorV2
{
    public partial class ButtonDoubleInputControl : InputControl<double>
    {
        #region Protected Data

        /// <summary>
        /// Conversion factor
        /// </summary>
        protected double ConvertFact;

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets or sets the value. You always get/set the value in the base unit,
        /// it sets the textbox to the converted data.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public override double Value
        {
            get { return inputValue; }

            set
            {
                // set in base units
                inputValue = value*ConvertFact;

                // display in set units
                _txtValue.Text = value.ToString();
            }
        }

        /// <summary>
        /// Sets the convert factor.
        /// </summary>
        /// <value>
        /// The convert factor.
        /// </value>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual double ConvertFactor
        {
            get { return ConvertFact; }
            set
            {
                ConvertFact = value;
                ValidateText();
            }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="ButtonDoubleInputControl"/> class.
        /// </summary>
        public ButtonDoubleInputControl()
        {
            InitializeComponent();
            ConvertFact = 1;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Updates the value form the source and sets the textbox.
        /// </summary>
        public override void UpdateValueFromSource()
        {
            if (BindingInfo == null)
                throw new ArgumentNullException("Error binding " + LblInputName + " to " + BindingSource +
                                                " with binding name " + BindingName);

            inputValue = (double) BindingInfo.GetValue(BindingSource, null);
            _txtValue.Text = string.Format("{0:0.#####}", 1/ConvertFact*inputValue);
        }

        #endregion

        #region Private Methods

        #endregion

        #region Events

        #endregion
    }
}