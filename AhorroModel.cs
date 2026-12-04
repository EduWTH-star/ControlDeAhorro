using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace MetadeAhorro.Model
{
	public class AhorroModel
	{
		public double CalcularAhorro(double ahorroacum, double ahorroact, double nuevaapor)
		{
			return (ahorroacum =  ahorroact + nuevaapor);
		}
		
		public double PorcentajeDeAvance(double metadeahorro, double ahorroacum)
		{
			return (ahorroacum / metadeahorro) * 100;
		}
	}
}
