using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvoidDependencyPropertyRelatedUpdate;

public partial class CharSelectorViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string? Text { get; set; } = string.Empty;

    [ObservableProperty]
    public partial IReadOnlyList<CharSelectorItemViewModel> Items { get; private set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<char>? SelectedChars { get; set; } = [];

    [RelayCommand]
    private void Complete()
    {
        _updateValueOnly = true;
        SelectedChars = Items
            .Where(item => item.IsSelected)
            .Select(item => item.Character)
            .ToList();
        _updateValueOnly = false;
    }

    partial void OnTextChanged(string? value)
    {
        Items = value?
            .Distinct()
            .Select(c => new CharSelectorItemViewModel(c))
            .ToList() ?? [];
        if (SelectedChars is not null && SelectedChars.Count > 0)
        {
            HashSet<char> selectedChars = SelectedChars.ToHashSet();
            foreach (CharSelectorItemViewModel item in Items)
            {
                item.IsSelected = selectedChars.Remove(item.Character);
            }
        }
        Complete();
    }

    partial void OnSelectedCharsChanged(IReadOnlyList<char>? value)
    {
        if (_updateValueOnly)
            return;

        _updateValueOnly = true;
        HashSet<char> selectedChars = value?.ToHashSet() ?? [];
        foreach (CharSelectorItemViewModel item in Items)
        {
            item.IsSelected = selectedChars.Remove(item.Character);
        }
        Complete();
        _updateValueOnly = false;
    }

    private bool _updateValueOnly;
}
