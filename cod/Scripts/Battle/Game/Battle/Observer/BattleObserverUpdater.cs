using Core;
using Core.Updater;
using Game.Battle.Ui;
using Inputs;
using Network.Connection;
using UnityEngine;

namespace Game.Battle.Observer
{
	public class BattleObserverUpdater : IUpdater
	{
		private readonly IUpdater _updaters;

		public BattleObserverUpdater(Transform hudContainer, BattleUiNoScaleView noScaleView, BattleScreenView battleScreenView, IRoomConnection roomConnectionsBattle, InputHandlersManager inputs, InputActions.ObserverActions inputActions, ObserverInputModel observerModel, CursorLockModel cursorLockModel, IRegisterDisposable registerDisposable)
		{
		}

		public void Update()
		{
		}
	}
}
