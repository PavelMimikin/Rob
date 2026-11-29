using Core.Updater;

namespace Inputs;

public interface IInputHandler
{
	(InputMask, IUpdater)[] Handlers { get; }

	InputHandlerPriority Priority { get; }
}
