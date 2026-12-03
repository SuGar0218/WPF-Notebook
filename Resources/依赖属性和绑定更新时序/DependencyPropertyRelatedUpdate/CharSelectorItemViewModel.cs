using CommunityToolkit.Mvvm.ComponentModel;

namespace DependencyPropertyRelatedUpdate;

internal partial class CharSelectorItemViewModel : ObservableObject
{
    public CharSelectorItemViewModel(char character)
    {
        Character = character;
    }

    public char Character { get; }

    [ObservableProperty]
    public partial bool IsSelected { get; set; }
}
