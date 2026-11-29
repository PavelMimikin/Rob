using Core;
using Core.Updater;
using Inputs;

namespace Game.Battle.Observer;

public class BattleObserverInputHandler : IInputHandler
{
	public (InputMask, IUpdater)[] Handlers { get; }

	public InputHandlerPriority Priority => InputHandlerPriority.Common;

	public BattleObserverInputHandler(InputActions.ObserverActions inputActions, ObserverInputModel observerModel, CursorLockModel cursorLockModel, IRegisterDisposable registerDisposable)
	{
	}
}
