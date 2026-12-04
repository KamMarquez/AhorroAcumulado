using System;
using System.Collections.Generic;
using System.Text;
using AhorroAcumulado.ViewModels;

namespace AhorroAcumulado.Views
{
	public partial class ViewAhorroAcumulado : ContentPage
	{
		public ViewAhorroAcumulado()
		{
			InitializeComponent();
			BindingContext = new ViewModels.AhorroAcumulado();
		}
	}
}
