namespace QuickMotorV2
{
    public interface IBindingInputInterface
    {
        string BindingName { get; set; }
        object BindingSource { get; set; }
        int Priority { get; set; }
        string InputName { get; set; }
        void ValidateText();

        void SetBinding(object source, string name);
        void UpdateValueFromSource();
        void UpdateSourceFromValue();
        void SetValue(object value);
    }
}