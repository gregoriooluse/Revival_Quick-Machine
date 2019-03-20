using System;
using System.Reflection;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class WindingDirectionInput : UserControl
    {
        #region Private Data

        /// <summary>
        /// Actual property this input is binding to
        /// </summary>
        private PropertyInfo _bindingInfo;

        /// <summary>
        /// Name of the property that this input is binding to
        /// </summary>
        private string _bindingName;

        /// <summary>
        /// Object this input is binding to
        /// </summary>
        private object _bindingSource;

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>
        /// The priority.
        /// </value>
        public int Priority { get; set; }

        /// <summary>
        /// Gets/sets the user control label
        /// </summary>
        /// <value>
        /// The name of the input.
        /// </value>
        public string InputName
        {
            set { LblInputName.Text = value; }
            get { return LblInputName.Text; }
        }

        /// <summary>
        /// Gets or sets the binding source.
        /// </summary>
        /// <value>
        /// The binding source.
        /// </value>
        public object BindingSource
        {
            get { return _bindingSource; }
            set
            {
                if (value == null)
                    return;

                _bindingSource = value;
                _bindingInfo = _bindingSource.GetType().GetProperty(_bindingName);
            }
        }

        /// <summary>
        /// Gets the binding info.
        /// </summary>
        public PropertyInfo BindingInfo
        {
            get { return _bindingInfo; }
        }

        /// <summary>
        /// Gets or sets the units.
        /// </summary>
        /// <value>
        /// The units.
        /// </value>
        public string Units
        {
            get { return _lblUnits.Text; }
            set { _lblUnits.Text = value; }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="WindingInput"/> class.
        /// </summary>
        public WindingDirectionInput()
        {
            InitializeComponent();
            _bindingName = "Direction";

            _cmbWindingDirection.Items.Add(WindingDirection.In);
            _cmbWindingDirection.Items.Add(WindingDirection.Out);
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Sets up the data binding.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="name">The name.</param>
        public void SetBinding(object source, string name)
        {
            if (source == null)
                throw new ArgumentException("Null source value");

            _bindingName = name;
            _bindingSource = source;

            _bindingInfo = _bindingSource.GetType().GetProperty(_bindingName);
        }

        /// <summary>
        /// Updates the value.
        /// </summary>
        public void UpdateValueFromSource()
        {
            if (_bindingInfo == null)
                throw new ArgumentNullException("Error binding " + LblInputName + " to " + _bindingSource +
                                                " with binding name " + _bindingName);

            _cmbWindingDirection.SelectedItem = _bindingInfo.GetValue(_bindingSource, null);
        }

        /// <summary>
        /// Updates the source from value.
        /// </summary>
        public void UpdateSourceFromValue()
        {
            if (_bindingInfo == null)
                throw new ArgumentNullException("Error binding " + LblInputName + " to " + _bindingSource +
                                                " with binding name " + _bindingName);

            _bindingInfo.SetValue(_bindingSource, _cmbWindingDirection.SelectedItem, null);
        }

        #endregion

        #region Private Methods

        #endregion

        #region Events

        /// <summary>
        /// Handles the SelectedIndexChanged event of the _cmbWindingPhase control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
        private void CmbWindingPhaseSelectedIndexChanged(object sender, EventArgs e)
        {
            if (_bindingInfo == null)
                throw new NullReferenceException("Error binding " + LblInputName + " to " + _bindingSource +
                                                 " with binding name " + _bindingName);

            _bindingInfo.SetValue(_bindingSource, _cmbWindingDirection.SelectedItem, null);
        }

        #endregion

    }
}