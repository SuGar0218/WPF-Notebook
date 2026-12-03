using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace DependencyPropertyRelatedUpdate;

public partial class CharSelectorBox : UserControl
{
    public CharSelectorBox()
    {
        InitializeComponent();
        contentRoot.DataContext = _viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    private readonly CharSelectorViewModel _viewModel = new();

    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(CharSelectorBox),
        new PropertyMetadata(string.Empty, (d, e) => ((CharSelectorBox)d).OnTextChanged(e))
    );

    private async void OnTextChanged(DependencyPropertyChangedEventArgs e)
    {
        _needUpdateViewModelText = true;
        await BeginUpdateViewModelPropertiesAsync();
    }

    public IReadOnlyList<char>? SelectedChars
    {
        get => (IReadOnlyList<char>)GetValue(SelectedCharsProperty);
        set => SetValue(SelectedCharsProperty, value);
    }

    public static readonly DependencyProperty SelectedCharsProperty = DependencyProperty.Register(
        nameof(SelectedChars),
        typeof(IReadOnlyList<char>),
        typeof(CharSelectorBox),
        new PropertyMetadata(default(IReadOnlyList<char>), (d, e) => ((CharSelectorBox)d).OnSelectedCharsChanged(e))
    );

    private async void OnSelectedCharsChanged(DependencyPropertyChangedEventArgs e)
    {
        if (!_isPrivateSelecting)
        {
            _needUpdateViewModelSelectedChars = true;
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
        if (_needUpdateViewModelText)
        {
            _needUpdateViewModelText = false;
            _viewModel.Text = Text;
        }
        if (_needUpdateViewModelSelectedChars)
        {
            _needUpdateViewModelSelectedChars = false;
            _isPrivateSelecting = true;
            _viewModel.SelectedChars = SelectedChars;
            _isPrivateSelecting = false;
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        CharSelectorViewModel viewModel = (CharSelectorViewModel)sender!;
        switch (e.PropertyName)
        {
            case nameof(viewModel.SelectedChars):
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    if (!_isPrivateSelecting)
                    {
                        _isPrivateSelecting = true;
                        SelectedChars = viewModel.SelectedChars;
                        _isPrivateSelecting = false;
                    }
                }));
                break;
                
            default:
                break;
        }
    }

    private bool _isPrivateSelecting;
    private bool _needUpdateViewModelText;
    private bool _needUpdateViewModelSelectedChars;
    private bool _isUpdatingViewModelProperties;
    private Action? _updateViewModelPropertiesAction;
}
