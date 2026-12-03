using CommunityToolkit.Mvvm.ComponentModel;

namespace AvoidDependencyPropertyRelatedUpdate;

internal partial class SelectionViewModel : ObservableObject
{
    public SelectionViewModel()
    {
        CharSelector = new CharSelectorViewModel();
        NumberSelector = new NumberSelectorViewModel();
    }

    public CharSelectorViewModel CharSelector { get; }
    public NumberSelectorViewModel NumberSelector { get; }

    public string Name { get; set; } = nameof(SelectionViewModel);

    [ObservableProperty]
    public partial string? Text { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<int>? Numbers { get; private set; } = [];

    partial void OnTextChanged(string? value)
    {
        List<int> numbers = [];
        foreach (char c in value ?? string.Empty)
        {
            if (char.IsNumber(c))
            {
                numbers.Add(c - '0');
            }
        }
        Numbers = numbers;
        NumberSelector.Numbers = numbers;
        CharSelector.Text = value;
    }
}
