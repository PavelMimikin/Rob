using Core.Updater;
using Inputs;

namespace Game.LoadingScreen;

public class LoadingScreenInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;
}
