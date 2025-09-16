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
}