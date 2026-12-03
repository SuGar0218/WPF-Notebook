using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace DependencyPropertyRelatedUpdate;

public partial class NumberSelectorBoxWithBug : UserControl
{
    public NumberSelectorBoxWithBug()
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
        typeof(NumberSelectorBoxWithBug),
        new PropertyMetadata(default(IReadOnlyList<int>), (d, e) => ((NumberSelectorBoxWithBug)d).OnNumbersChanged(e))
    );

    private void OnNumbersChanged(DependencyPropertyChangedEventArgs e)
    {
        _viewModel.Numbers = (IReadOnlyList<int>)e.NewValue;
    }

    public IReadOnlyList<int>? SelectedNumbers
    {
        get => (IReadOnlyList<int>)GetValue(SelectedNumbersProperty);
        set => SetValue(SelectedNumbersProperty, value);
    }

    public static readonly DependencyProperty SelectedNumbersProperty = DependencyProperty.Register(
        nameof(SelectedNumbers),
        typeof(IReadOnlyList<int>),
        typeof(NumberSelectorBoxWithBug),
        new PropertyMetadata(default(IReadOnlyList<int>), (d, e) => ((NumberSelectorBoxWithBug)d).OnSelectedNumbersChanged(e))
    );

    private void OnSelectedNumbersChanged(DependencyPropertyChangedEventArgs e)
    {
        if (!_isPrivateSelecting)
        {
            _viewModel.SelectedNumbers = (IReadOnlyList<int>?)e.NewValue;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        NumberSelectorViewModel viewModel = (NumberSelectorViewModel)sender!;
        switch (e.PropertyName)
        {
            case nameof(viewModel.SelectedNumbers):
                if (!_isPrivateSelecting)
                {
                    _isPrivateSelecting = true;
                    SelectedNumbers = viewModel.SelectedNumbers;
                    _isPrivateSelecting = false;
                }
                break;

            default:
                break;
        }
    }

    private bool _isPrivateSelecting;
}
