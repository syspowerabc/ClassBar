using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ClassBar.Actions.Settings;

public enum SetterMode { Manual, NoChange, Syncing }

public class PropertySetter<T> : INotifyPropertyChanged
{
    private T _value;
    private SetterMode _mode; // 假设 Mode 是 string，根据你的实际类型调整

    public T Value
    {
        get => _value;
        set
        {
            if (!EqualityComparer<T>.Default.Equals(_value, value))
            {
                _value = value;
                OnPropertyChanged();
            }
        }
    }

    public SetterMode Mode // 此处以 string 为例，请替换为你的实际类型（如枚举）
    {
        get => _mode;
        set
        {
            if (_mode != value)
            {
                _mode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ModeBool));
            }
        }
    }

    public bool ModeBool => _mode == SetterMode.Manual;

    // 构造函数（可选）
    public PropertySetter() { }
    public PropertySetter(T initialValue) => _value = initialValue;
    
    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}