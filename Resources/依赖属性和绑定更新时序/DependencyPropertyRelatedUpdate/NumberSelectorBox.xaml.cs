using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace DependencyPropertyRelatedUpdate;

public partial class NumberSelectorBox : UserControl
{
    public NumberSelectorBox()
    {
        InitializeComponent();
        contentRoot.DataContext = _viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private readonly NumberSelectorViewModel _viewModel = new();

    public IReadOnlyList<int> Numbers
    {
        get => (IReadOnlyList<int>)GetValue(NumbersProperty);
        set => SetValue(NumbersProperty, value);
    }

    public static readonly DependencyProperty NumbersProperty = DependencyProperty.Register(
        nameof(Numbers),
        typeof(IReadOnlyList<int>),
        typeof(NumberSelectorBox),
        new PropertyMetadata(default(IReadOnlyList<int>), (d, e) => ((NumberSelectorBox)d).OnNumbersChanged(e))
    );

    private async void OnNumbersChanged(DependencyPropertyChangedEventArgs e)
    {
        _needUpdateViewModelNumbers = true;
        await BeginUpdateViewModelPropertiesAsync();
    }

    public IReadOnlyList<int>? SelectedNumbers
    {
        get => (IReadOnlyList<int>)GetValue(SelectedNumbersProperty);
        set => SetValue(SelectedNumbersProperty, value);
    }

    public static readonly DependencyProperty SelectedNumbersProperty = DependencyProperty.Register(
        nameof(SelectedNumbers),
        typeof(IReadOnlyList<int>),
        typeof(NumberSelectorBox),
        new PropertyMetadata(default(IReadOnlyList<int>), (d, e) => ((NumberSelectorBox)d).OnSelectedNumbersChanged(e))
    );

    private async void OnSelectedNumbersChanged(DependencyPropertyChangedEventArgs e)
    {
        if (!_isPrivateSelecting)
        {
            _needUpdateViewModelSelectedNumbers = true;
            await BeginUpdateViewModelPropertiesAsync();
        }
    }

    private async Task BeginUpdateViewModelPropertiesAsync()
    {
        if (_isUpdatingViewModelProperties)
            return;

        _isUpdatingViewModelProperties = true;
        _updateViewModelPropertiesAction ??= UpdateViewModelProperties;
        await Dispatcher.BeginInvoke(_updateViewModelPropertiesAction);
        _isUpdatingViewModelProperties = false;
    }

    private void UpdateViewModelProperties()
    {
        if (_needUpdateViewModelNumbers)
        {
            _needUpdateViewModelNumbers = false;
            _viewModel.Numbers = Numbers;
        }
        if (_needUpdateViewModelSelectedNumbers)
        {
            _needUpdateViewModelSelectedNumbers = false;
            _isPrivateSelecting = true;
            _viewModel.SelectedNumbers = SelectedNumbers;
            _isPrivateSelecting = false;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        NumberSelectorViewModel viewModel = (NumberSelectorViewModel)sender!;
        switch (e.PropertyName)
        {
            case nameof(viewModel.SelectedNumbers):
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (!_isPrivateSelecting)
                    {
                        _isPrivateSelecting = true;
                        SelectedNumbers = viewModel.SelectedNumbers;
                        _isPrivateSelecting = false;
                    }
                }));
                break;

            default:
                break;
        }
    }

    private bool _isPrivateSelecting;
    private bool _needUpdateViewModelNumbers;
    private bool _needUpdateViewModelSelectedNumbers;
    private bool _isUpdatingViewModelProperties;
    private Action? _updateViewModelPropertiesAction;
}
