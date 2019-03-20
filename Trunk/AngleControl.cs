namespace QuickMotorV2
{
    public class AngleControl : InputControl<Angle>
    {
        /// <summary>
        /// Sets value of the input control
        /// </summary>
        /// <param name="value"></param>
        public override void SetValue(object value)
        {
            var temp = (double) value;
            inputValue = new Angle {AngleInDegrees = (float) temp};

            UpdateSourceFromValue();
            QuickMotorV2.Events.FireInputChangedSweep(this,
                                                      new Events.InputChangedEventArgs(Priority, LblInputName.Text));
        }
    }
}