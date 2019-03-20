using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class WindingInput : UserControl, IBindingInputInterface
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

        private string _helpText;

        /// <summary>
        /// Index of Null choice
        /// </summary>
        private int _nullIndex;

        /// <summary>
        /// Determines the order of update - for instance you want to update 
        /// the height of the tooth before you update the foot height percent.
        /// </summary>
        private int _priority;

        #endregion

        #region Public Properties

        public string HelpText
        {
            get { return _helpText; }
            set
            {
                _helpText = value;
                _helpToolTip.SetToolTip(LblInputName, value);
            }
        }

        /// <summary>
        /// Gets or sets the index of the null.
        /// </summary>
        /// <value>
        /// The index of the null.
        /// </value>
        public int NullIndex
        {
            get { return _nullIndex; }
            set { _nullIndex = value; }
        }

        /// <summary>
        /// Sets the phases.
        /// </summary>
        /// <value>
        /// The phases.
        /// </value>
        public List<Object> Items
        {
            set
            {
                _cmbWindingPhase.Items.Clear();
                _cmbWindingPhase.Items.AddRange(value.ToArray());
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

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>
        /// The priority.
        /// </value>
        public int Priority
        {
            get { return _priority; }
            set { _priority = value; }
        }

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
        /// Gets or sets the name of the binding.
        /// </summary>
        /// <value>
        /// The name of the binding.
        /// </value>
        public string BindingName
        {
            get { return _bindingName; }
            set { _bindingName = value; }
        }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="WindingInput"/> class.
        /// </summary>
        public WindingInput()
        {
            InitializeComponent();
            _nullIndex = -1;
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

            object value = _bindingInfo.GetValue(_bindingSource, null);

            if (value == null)
                _cmbWindingPhase.SelectedIndex = _nullIndex;

            else
                _cmbWindingPhase.SelectedItem = value;
        }

        /// <summary>
        /// Updates the source from value.
        /// </summary>
        public void UpdateSourceFromValue()
        {
            if (_bindingInfo == null)
                throw new ArgumentNullException("Error binding " + LblInputName + " to " + _bindingSource +
                                                " with binding name " + _bindingName);

            _bindingInfo.SetValue(_bindingSource, _cmbWindingPhase.SelectedItem, null);
        }

        public void SetValue(object value)
        {
        }

        public void ValidateText()
        {
            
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

            try
            {
                _bindingInfo.SetValue(_bindingSource, _cmbWindingPhase.SelectedItem, null);
            }
            catch (ArgumentException)
            {
                _bindingInfo.SetValue(_bindingSource, null, null);
            }

            QuickMotorV2.Events.FireInputChanged(this, new Events.InputChangedEventArgs(_priority, _bindingName));
        }

        #endregion
    }
}