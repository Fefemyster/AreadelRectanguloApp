using Area_del_Rectángulo_App.ViewModel;
namespace Area_del_Rectángulo_App.Views;

public partial class MainView : ContentPage
{
	MainViewModel viewModel;
	public MainView()
	{
		InitializeComponent();
		viewModel = new MainViewModel();
		BindingContext = viewModel;
    }
    private void OnNumberOnly(object sender, TextChangedEventArgs e)
    {
        var entry = sender as Entry;

        if (!string.IsNullOrEmpty(e.NewTextValue) &&
            !double.TryParse(e.NewTextValue, out _))
        {
        
            entry.Text = e.OldTextValue;
        }
    }


}