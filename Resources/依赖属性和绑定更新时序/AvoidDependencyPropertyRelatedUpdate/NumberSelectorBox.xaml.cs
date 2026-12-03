using System.Windows;
using System.Windows.Controls;

namespace AvoidDependencyPropertyRelatedUpdate;

public partial class NumberSelectorBox : UserControl
{
    public NumberSelectorBox()
    {
        InitializeComponent();
    }

    public NumberSelectorViewModel ViewModel
    {
        get => (NumberSelectorViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(NumberSelectorViewModel),
        typeof(NumberSelectorBox),
        new PropertyMetadata(default(NumberSelectorViewModel), (d, e) => ((NumberSelectorBox)d).OnViewModelChanged(e))
    );

    private void OnViewModelChanged(DependencyPropertyChangedEventArgs e)
    {
        contentRoot.DataContext = e.NewValue;
    }
}
