using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace DependencyPropertyRelatedUpdate;

public partial class CharSelectorBoxWithBug : UserControl
{
    public CharSelectorBoxWithBug()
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
        typeof(CharSelectorBoxWithBug),
        new PropertyMetadata(string.Empty, (d, e) => ((CharSelectorBoxWithBug)d).OnTextChanged(e))
    );

    private void OnTextChanged(DependencyPropertyChangedEventArgs e)
    {
        _viewModel.Text = (string?)e.NewValue;
    }

    public IReadOnlyList<char>? SelectedChars
    {
        get => (IReadOnlyList<char>)GetValue(SelectedCharsProperty);
        set => SetValue(SelectedCharsProperty, value);
    }

    public static readonly DependencyProperty SelectedCharsProperty = DependencyProperty.Register(
        nameof(SelectedChars),
        typeof(IReadOnlyList<char>),
        typeof(CharSelectorBoxWithBug),
        new PropertyMetadata(default(IReadOnlyList<char>), (d, e) => ((CharSelectorBoxWithBug)d).OnSelectedCharsChanged(e))
    );

    private void OnSelectedCharsChanged(DependencyPropertyChangedEventArgs e)
    {
        if (!_isPrivateSelecting)
        {
            _viewModel.SelectedChars = (IReadOnlyList<char>?)e.NewValue;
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
}
