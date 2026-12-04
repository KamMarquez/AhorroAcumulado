using System.ComponentModel;
using System.Windows.Input;

namespace AhorroAcumulado.ViewModels
{
	public class AhorroAcumulado : INotifyPropertyChanged
	{
		private decimal ahorroActual = 0;
		private decimal nuevaAportacion = 0;
		private decimal metaAhorro = 0;
		private decimal Resultado = 0;
		private string Mensaje = "";

		public event PropertyChangedEventHandler PropertyChanged;

		public decimal AhorroActual
		{
			get => ahorroActual;
			set
			{
				ahorroActual = 0;
				OnPropertyChanged(nameof(ahorroActual));
			}
		}

		public decimal NuevaAportacion
		{
			get => nuevaAportacion;
			set
			{
				nuevaAportacion = value;
				OnPropertyChanged(nameof(nuevaAportacion));
			}
		}

		public string resultado
		{
			get => resultado;
			set
			{
				resultado = value;
				OnPropertyChanged(nameof(Resultado));
			}
		}

		public string mensaje
		{
			get => mensaje;
			set
			{
				mensaje = value;
				OnPropertyChanged(nameof(Mensaje));
			}
		}

		public ICommand CalcularCommand { get; }

		public AhorroAcumuladoViewModel()
		{
			CalcularCommand = new Command(Calcular);

		}

		private void Calcular()
		{
			resultado = "";
			mensaje = "";

			if (!decimal.TryParse(ahorroActual.ToString(), out decimal num1) ||
				!decimal.TryParse(nuevaAportacion.ToString(), out decimal num2))
			{
				mensaje = "Ingresa datos numéricos válidos.";
				return;
			}

			AhorroAcumulado ahorroAcumulado = new AhorroAcumulado
			{
				ahorroActual = num1,
				nuevaAportacion = num2
			};

			decimal total = ahorroAcumulado.CalcularCommand();

			resultado = total.ToString("F2");
		}

		private void OnPropertyChanged(string propiedad)
		{
			PropertyChanged?.Invoke(
				this,
				new PropertyChangedEventArgs(propiedad));
		}
	}
}
