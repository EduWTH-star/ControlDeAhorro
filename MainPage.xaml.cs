using MetadeAhorro.ViewModels;

namespace PresupuestoMensual
{
	public partial class MainPage : ContentPage
	{
		public MainPage()
		{
			InitializeComponent();
			BindingContext = new AhorroViewModel();
		}
	}
}
