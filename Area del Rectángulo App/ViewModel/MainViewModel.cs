using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Area_del_Rectángulo_App.Models;


namespace Area_del_Rectángulo_App.ViewModel
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private double baseRectangulo;

        [ObservableProperty]
        private double altura;

        [ObservableProperty]
        private double area;

        [RelayCommand]
        private async Task CalcularArea()
        {

            AreaRectanguloApp areaRectangulo = new AreaRectanguloApp(BaseRectangulo, Altura);

            if(BaseRectangulo <= 0 || Altura <=0) {                 
                await Application.Current!.MainPage!.DisplayAlert("Error", "La base del rectángulo o el area debe ser mayor que cero.", "OK");
                return;
            }
            else
            {
                Area = baseRectangulo * altura;
                await Application.Current!.MainPage!.DisplayAlert("Resultado", $"El área del rectángulo es: {Area}", "OK");
            }
               
        }

        [RelayCommand]
        private void Clean()
        {
            BaseRectangulo = 0;
            Altura = 0;
            Area = 0;
        }

    }
}
