using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace QuickMotorV2
{
    public enum EventType
    {
        MotorInputChange,
        ShapeInputChange
    }


    public partial class InputControl<T> : UserControl, IBindingInputInterface where T : IComparable<T>
    {
        
        /// <summary>
        /// Object this input is binding to
        /// </summary>
        private object _bindingSource;

        /// <summary>
        /// Picture showing motor part for context menu
        /// </summary>
        private string _helpPic;

        /// <summary>
        /// Help text for context menu
        /// </summary>
        private string _helpText;

        /// <summary>
        /// User input value
        /// </summary>
        protected T inputValue;        

        /// <summary>
        /// Initializes a new instance of the <see cref="InputControl&lt;T&gt;"/> class.
        /// </summary>
        public InputControl()
        {
            InitializeComponent();

            EventType = EventType.MotorInputChange;

            try
            {
                // Set the min/max and values as the double/int min/max values 
                var maxValue = MaxValue.GetType().GetField("MaxValue");
                MaxValue = (T) maxValue.GetValue(null);

                var minValue = MinValue.GetType().GetField("MinValue");
                MinValue = (T) minValue.GetValue(null);
            }

            catch (NullReferenceException)
            {
            }
        }

        /// <summary>
        /// Gets or sets the help pic.
        /// </summary>
        /// <value>
        /// The help pic.
        /// </value>
        public string HelpPic
        {
            get { return _helpPic; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    return;

                // String used to offset the picture
                _helpToolTip.SetToolTip(LblInputName,
                                        "22222222222222222222222222222222222222222222222222222222222222" +
                                        " \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n" +
                                        " \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n \r\n");
                _helpPic = value;
            }
        }

        /// <summary>
        /// Gets or sets the type of the event to fire when input changes
        /// </summary>
        /// <value>
        /// The type of the event.
        /// </value>
        public EventType EventType { get; set; }

        /// <summary>
        /// Gets or sets the help text.
        /// </summary>
        /// <value>
        /// The help text.
        /// </value>
        public string HelpText
        {
            get { return _helpText; }
            set
            {
                if (string.IsNullOrEmpty(value) || value == ".")
                    // the last one is due to Visual Studios being dumb - won't let me delete entry
                    return;

                _helpText = value;
                _helpToolTip.SetToolTip(LblInputName, value);
            }
        }

        /// <summary>
        /// Gets or sets the value - also sets the textbox text.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public virtual T Value
        {
            get { return inputValue; }

            set
            {
                _txtValue.Text = value.ToString();
                inputValue = value;
            }
        }

        /// <summary>
        /// Gets the binding info.
        /// </summary>
        public PropertyInfo BindingInfo { get; private set; }

        /// <summary>
        /// Sets the min value.
        /// </summary>
        /// <value>
        /// The min value.
        /// </value>
        public T MinValue { private get; set; }

        /// <summary>
        /// Sets the max value.
        /// </summary>
        /// <value>
        /// The max value.
        /// </value>
        public T MaxValue { private get; set; }

        /// <summary>
        /// Gets or sets the units.
        /// </summary>
        /// <value>
        /// The units.
        /// </value>
        public virtual string Units
        {
            get { return _lblUnits.Text; }
            set { _lblUnits.Text = value; }
        }

        #region IBindingInputInterface Members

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
        /// Gets or sets the name of the binding.
        /// </summary>
        /// <value>
        /// The name of the binding.
        /// </value>
        public string BindingName { get; set; }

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
                BindingInfo = _bindingSource.GetType().GetProperty(BindingName);
            }
        }

        /// <summary>
        /// Sets up the data binding.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="name">The name.</param>
        public void SetBinding(object source, string name)
        {
            if (source == null)
                throw new ArgumentException("Null source value");

            BindingName = name;
            _bindingSource = source;

            BindingInfo = _bindingSource.GetType().GetProperty(BindingName);
        }

        /// <summary>
        /// Updates the value.
        /// </summary>
        public virtual void UpdateValueFromSource()
        {
            if (BindingInfo == null)
                throw new ArgumentNullException("Error binding " + LblInputName + " to " + _bindingSource +
                                                " with binding name " + BindingName);

            inputValue = (T) BindingInfo.GetValue(_bindingSource, null);
            _txtValue.Text = string.Format("{0:0.#####}", inputValue);
        }

        /// <summary>
        /// Updates the source from value.
        /// </summary>
        public void UpdateSourceFromValue()
        {
            if (BindingInfo == null)
                throw new ArgumentNullException("Error binding " + LblInputName + " to " + _bindingSource +
                                                " with binding name " + BindingName);

            BindingInfo.SetValue(_bindingSource, inputValue, null);
        }

        /// <summary>
        /// Sets the value.
        /// </summary>
        /// <param name="value">The value.</param>
        public virtual void SetValue(object value)
        {
            inputValue = (T) value;

            UpdateSourceFromValue();
            QuickMotorV2.Events.FireInputChangedSweep(this,
                                                      new Events.InputChangedEventArgs(Priority, LblInputName.Text));
        }

        #endregion

        /// <summary>
        /// Validates the text in the textbox - fires the input changed event
        /// </summary>
        public void ValidateText()
        {
            T temp = inputValue;

            MethodInfo tryParse = typeof (T).GetMethod("TryParse", BindingFlags.Static | BindingFlags.Public, null,
                                                       new[] {typeof (string), typeof (T).MakeByRefType()}, null);

            _errorProvider.SetIconAlignment(_txtValue, ErrorIconAlignment.MiddleLeft);

            if (!(bool) tryParse.Invoke(null, new object[] {_txtValue.Text, temp}))
            {
                _errorProvider.SetError(_txtValue, "Please enter a valid number");
                throw new ArgumentException("Unable to read - " + LblInputName);
            }
            MethodInfo parse = typeof (T).GetMethod("Parse", BindingFlags.Static | BindingFlags.Public, null,
                                                    new[] {typeof (string)}, null);

            temp = (T) parse.Invoke(null, new object[] {_txtValue.Text});

            if (temp.CompareTo(MinValue) <= 0 || temp.CompareTo(MaxValue) >= 0)
            {
                _errorProvider.SetError(_txtValue, "Number is not in the range (" + MinValue + ", " + MaxValue + ")");
                throw new ArgumentException("Value in " + LblInputName + " is out of range");
            }

            _errorProvider.SetError(_txtValue, string.Empty);

            Value = temp;

            if (BindingInfo == null)
                throw new NullReferenceException("Error binding " + LblInputName + " to " + _bindingSource +
                                                 " with binding name " + BindingName);

            BindingInfo.SetValue(_bindingSource, inputValue, null);

            if(EventType == EventType.MotorInputChange)
                QuickMotorV2.Events.FireInputChanged(this, new Events.InputChangedEventArgs(Priority, BindingName));

            else
                QuickMotorV2.Events.FireShapeInputChanged(this, new Events.InputChangedEventArgs(Priority, BindingName));

        }

        /// <summary>
        /// Handles the Validating event of the _txtValue control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="System.ComponentModel.CancelEventArgs"/> instance containing the event data.</param>
        private void TxtValueValidating(object sender, CancelEventArgs e)
        {
            try
            {
                ValidateText();
            }
            catch (ArgumentException)
            {
            }
            catch (NullReferenceException exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void HelpToolTipDraw(object sender, DrawToolTipEventArgs e)
        {
            e.DrawBackground();
            e.DrawBorder();
            e.DrawText();

            if (string.IsNullOrEmpty(_helpPic))
                return;

            var image = new Bitmap(_helpPic);

            e.Graphics.DrawImage(image, new Point(0, 0));
        }

        private void TxtValueTextChanged(object sender, EventArgs e)
        {
            int n;

            switch (Name)
            {
                case "_motorNumTurns":
                    if (!int.TryParse(_txtValue.Text, out n))
                        return;
                    QuickMotorV2.Events.FireNumTurnsChanged(this,
                                                            n == 0
                                                                ? new Events.NumChangedArgs(true)
                                                                : new Events.NumChangedArgs(false));
                    break;
                case "_windingNumTurns":
                    if (!int.TryParse(_txtValue.Text, out n))
                        return;
                    QuickMotorV2.Events.FireNumTurnsNonUniformChanged(this,
                                                                      n == 0
                                                                          ? new Events.NumChangedArgs(true)
                                                                          : new Events.NumChangedArgs(false));
                    break;
            }
        }
    }
}