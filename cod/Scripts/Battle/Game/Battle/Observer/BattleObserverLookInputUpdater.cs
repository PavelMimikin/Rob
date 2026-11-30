using Core.Updater;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Battle.Observer
{
	public class BattleObserverLookInputUpdater : IUpdater
	{
		private readonly ObserverInputModel _observerModel;

		private readonly InputAction _lookAction;

		private Vector3 _orientation;

		private Vector3 _orientationLerp;

		public BattleObserverLookInputUpdater(InputActions.ObserverActions actions, ObserverInputModel observerModel)
		{
		}

		public void Update()
		{
		}
	}
}
