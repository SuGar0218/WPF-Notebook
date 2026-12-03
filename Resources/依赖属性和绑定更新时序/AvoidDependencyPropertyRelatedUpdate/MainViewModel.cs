using CommunityToolkit.Mvvm.ComponentModel;

namespace AvoidDependencyPropertyRelatedUpdate;

internal partial class MainViewModel : ObservableObject
{
    public MainViewModel()
    {
        TestViewModels =
        [
            new SelectionViewModel { Name = "SelectionViewModel 1" },
            new SelectionViewModel { Name = "SelectionViewModel 2" },
            new SelectionViewModel { Name = "SelectionViewModel 3" }
        ];
        SelectedTestViewModel = TestViewModels[0];
    }

    public IReadOnlyList<SelectionViewModel> TestViewModels { get; }

    [ObservableProperty]
    public partial SelectionViewModel? SelectedTestViewModel { get; set; }
}
