using Core;
using Core.Updater;

namespace Game.Battle.Observer
{
	public class BattleObserverMainActionsInputUpdater : IUpdater
	{
		private readonly InputActions.ObserverActions _inputActions;

		private readonly ObserverInputModel _observerModel;

		private readonly CursorLockModel _cursorLockModel;

		private bool _hasLock;

		public BattleObserverMainActionsInputUpdater(InputActions.ObserverActions inputActions, ObserverInputModel observerModel, CursorLockModel cursorLockModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
