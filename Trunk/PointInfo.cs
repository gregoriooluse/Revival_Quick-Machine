using System.Windows.Forms;

namespace QuickMotorV2
{
    public partial class PointInfo : UserControl
    {
        public PointInfo()
        {
            InitializeComponent();
            _xInputControl.EventType = EventType.ShapeInputChange;
            _yInputControl.EventType = EventType.ShapeInputChange;            
        }

        /// <summary>
        /// Sets or gets the point.
        /// </summary>
        /// <value>
        /// The point.
        /// </value>
        public FemmPoint Point
        {
            set 
            {
                _xInputControl.BindingSource = value;
                _yInputControl.BindingSource = value;
            }
            
            get { return (FemmPoint) _xInputControl.BindingSource; }
        }

        /// <summary>
        /// Updates the input controls
        /// </summary>
        public void UpdateControl()
        {
            _xInputControl.UpdateValueFromSource();
            _yInputControl.UpdateValueFromSource();
        }
        
        
    }
}
