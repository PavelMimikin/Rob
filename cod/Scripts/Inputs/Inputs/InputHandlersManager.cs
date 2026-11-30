using System.Collections.Generic;

namespace Inputs
{
	public class InputHandlersManager
	{
		private readonly LinkedList<IInputHandler> _handlers;

		public InputHandlersManager(LinkedList<IInputHandler> handlers)
		{
		}

		public void Add(IInputHandler handler)
		{
		}

		public void Remove(IInputHandler handler)
		{
		}

		public bool HasHandlerAbove(InputHandlerPriority priority)
		{
			return false;
		}

		public bool IsMaskBlockedAbove(InputMask mask, InputHandlerPriority priority)
		{
			return false;
		}
	}
}
