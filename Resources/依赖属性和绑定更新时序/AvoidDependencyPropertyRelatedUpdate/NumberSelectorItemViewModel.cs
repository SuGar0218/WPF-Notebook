using CommunityToolkit.Mvvm.ComponentModel;

namespace AvoidDependencyPropertyRelatedUpdate;

public partial class NumberSelectorItemViewModel : ObservableObject
{
    public NumberSelectorItemViewModel(int number)
    {
        Number = number;
    }

    public int Number { get; }

    [ObservableProperty]
    public partial bool IsSelected { get; set; }
}
