using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class ArcInfo : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArcInfo"/> class.
        /// </summary>
        public ArcInfo()
        {
            InitializeComponent();
            _arclLengthInput.EventType = EventType.ShapeInputChange;
        }

        /// <summary>
        /// Sets the arc line.
        /// </summary>
        /// <value>
        /// The arc line.
        /// </value>
        public FemmArcLine ArcLine
        {
            set { _arclLengthInput.BindingSource = value; }
            get { return (FemmArcLine) _arclLengthInput.BindingSource; }
        }

        /// <summary>
        /// Updates the user control
        /// </summary>
        public void UpdateControl()
        {
            _arclLengthInput.UpdateValueFromSource();
        }

    }
}
