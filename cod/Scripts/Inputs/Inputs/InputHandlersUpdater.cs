using System.Collections.Generic;
using Core.Updater;

namespace Inputs
{
	public class InputHandlersUpdater : IUpdater
	{
		private readonly LinkedList<IInputHandler> _handlers;

		public InputHandlersUpdater(LinkedList<IInputHandler> handlers)
		{
		}

		public void Update()
		{
		}
	}
}
