using System;

namespace Tripolygon.UModeler.UI.Input
{
	public interface IAction
	{
		event EventHandler CanInvokeChanged;

		bool CanInvoke(object parameter);

		void Invoke(object parameter);
	}
}
