using System.Windows;
using System.Windows.Controls;

namespace AvoidDependencyPropertyRelatedUpdate;

public partial class CharSelectorBox : UserControl
{
    public CharSelectorBox()
    {
        InitializeComponent();
    }

    public CharSelectorViewModel ViewModel
    {
        get => (CharSelectorViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(CharSelectorViewModel),
        typeof(CharSelectorBox),
        new PropertyMetadata(default(CharSelectorViewModel), (d, e) => ((CharSelectorBox)d).OnViewModelChanged(e))
    );

    private void OnViewModelChanged(DependencyPropertyChangedEventArgs e)
    {
        contentRoot.DataContext = e.NewValue;
    }
}
