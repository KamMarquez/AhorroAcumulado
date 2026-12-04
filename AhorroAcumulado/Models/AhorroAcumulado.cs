using System.ComponentModel;
using System.Windows.Input;
namespace AhorroAcumulado.Models
{
	public class AhorroAcumulado
	{
		public decimal AhorroActual { get; set; }
		public decimal NuevaAportacion { get; set; }

		public decimal MetaAhorro { get; set; }

		public decimal AhorroAcumuladoTotal()
		{
			return AhorroActual + NuevaAportacion;
		}

		public decimal PorcentajeDeAvance()
		{
			if (MetaAhorro == 0)
			{
				return 0;
			}
			return (AhorroAcumuladoTotal() / MetaAhorro) * 100;
		}	
	}
}
