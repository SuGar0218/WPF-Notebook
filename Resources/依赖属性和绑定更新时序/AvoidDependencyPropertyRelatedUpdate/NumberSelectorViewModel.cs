using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvoidDependencyPropertyRelatedUpdate;

public partial class NumberSelectorViewModel : ObservableObject
{
    [ObservableProperty]
    public partial IReadOnlyList<int> Numbers { get; set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<NumberSelectorItemViewModel> Items { get; private set; } = [];

    [ObservableProperty]
    public partial IReadOnlyList<int>? SelectedNumbers { get; set; } = [];

    [RelayCommand]
    private void Complete()
    {
        _updateValueOnly = true;
        SelectedNumbers = Items
            .Where(item => item.IsSelected)
            .Select(item => item.Number)
            .ToList();
        _updateValueOnly = false;
    }

    partial void OnNumbersChanged(IReadOnlyList<int> value)
    {
        Items = value?
            .Distinct()
            .Select(n => new NumberSelectorItemViewModel(n))
            .ToList() ?? [];
        if (SelectedNumbers is not null && SelectedNumbers.Count > 0)
        {
            HashSet<int> selectedNumbers = SelectedNumbers.ToHashSet();
            foreach (NumberSelectorItemViewModel item in Items)
            {
                item.IsSelected = selectedNumbers.Remove(item.Number);
            }
        }
        Complete();
    }

    partial void OnSelectedNumbersChanged(IReadOnlyList<int>? value)
    {
        if (_updateValueOnly)
            return;

        _updateValueOnly = true;
        HashSet<int> selectedNumbers = value?.ToHashSet() ?? [];
        foreach (NumberSelectorItemViewModel item in Items)
        {
            item.IsSelected = selectedNumbers.Remove(item.Number);
        }
        Complete();
        _updateValueOnly = false;
    }

    private bool _updateValueOnly;
}
