using CommunityToolkit.Mvvm.ComponentModel;

namespace DependencyPropertyRelatedUpdate;

internal partial class SelectionViewModel : ObservableObject
{
    public string Name { get; set; } = nameof(SelectionViewModel);

    [ObservableProperty]
    public partial string? Text { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<char>? SelectedChars { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<int>? Numbers { get; private set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<int>? SelectedNumbers { get; set; } = [];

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
    }
}
