using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using MetadeAhorro.Model;

namespace MetadeAhorro.ViewModels
{
	public class AhorroViewModel : INotifyPropertyChanged
	{
		private string ahorroacumulado = "";
		private string ahorroactual = "";
		private string nuevaaportacion = "";
		private string metadeahorro = "";
		private string mensaje = "";
		private string categoria = "";

		public event PropertyChangedEventHandler PropertyChanged;

		public string AhorroAcumulado
        {
			get => ahorroacumulado;
			set
			{
                ahorroacumulado = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AhorroAcumulado)));
			}
		}

		public string AhorroActual
        {
			get => ahorroactual;
			set
			{
                ahorroactual = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AhorroActual)));
			}
		}

		public string NuevaAportacion
        {
			get => nuevaaportacion;
			set
			{
                nuevaaportacion = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NuevaAportacion)));
			}
		}

		public string MetaDeAhorro
        {
			get => metadeahorro;
			set
			{
                metadeahorro = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MetaDeAhorro)));
			}
		}

		public string Mensaje
		{
			get => mensaje;
			set
			{
				mensaje = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Mensaje)));
			}
		}
		public string Categoria
        {
			get => categoria;
			set
			{
                categoria = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Categoria)));
			}
		}

		public ICommand CalcularCommand { get; }
		public AhorroViewModel()
		{
			CalcularCommand = new Command(Calcular);
		}

		private void Calcular()
		{
			if (!double.TryParse(MetaDeAhorro, out double ma) ||
				!double.TryParse(AhorroActual, out double aa) ||
				!double.TryParse(NuevaAportacion, out double na))
			{
				Mensaje = "Ingresa todos los datos";

                Categoria = "";
				return;
			}

			if (ma <= 0 || aa< 0 || na < 0)
			{
				Mensaje = "Los ingresos deben ser mayores a 0 y los gastos mayores o iguales a cero";
                Categoria = "";
				return;
			}

			AhorroModel modelo = new AhorroModel();

			double ahorro = modelo.CalcularAhorro(ma, aa, na);

			double porcentaje = modelo.PorcentajeDeAvance(ahorro, aa);

			ahorroactual = ahorro.ToString("F2") + "$";
			Mensaje = "";

			if (porcentaje < 25)
                Categoria = "Inicial";
			else if (porcentaje < 50)
				Categoria = "En progreso";
			else if (porcentaje < 100)
				Categoria = "Avanzado";
			else if (porcentaje > 100)
				Categoria = "Meta Cumplida";
		}
	}
}
