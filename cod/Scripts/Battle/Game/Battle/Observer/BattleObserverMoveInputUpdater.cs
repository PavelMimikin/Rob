using Core.Updater;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Battle.Observer
{
	public class BattleObserverMoveInputUpdater : IUpdater
	{
		private readonly InputAction _moveAction;

		private readonly InputAction _downAction;

		private readonly InputAction _upAction;

		private readonly InputAction _moveAcceleration;

		private readonly ObserverInputModel _observerModel;

		private Vector3 _worldPosition;

		private Vector3 _worldPositionLerp;

		public BattleObserverMoveInputUpdater(InputActions.ObserverActions actions, ObserverInputModel observerModel)
		{
		}

		public void Update()
		{
		}
	}
}
