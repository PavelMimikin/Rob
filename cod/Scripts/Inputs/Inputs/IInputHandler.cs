using System;
using Core.Updater;

namespace Inputs
{
	public interface IInputHandler
	{
		ValueTuple<InputMask, IUpdater>[] Handlers { get; }

		InputHandlerPriority Priority { get; }
	}
}
