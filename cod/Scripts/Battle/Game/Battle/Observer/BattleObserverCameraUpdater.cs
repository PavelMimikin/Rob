using Core.Updater;
using UnityEngine;

namespace Game.Battle.Observer
{
	public class BattleObserverCameraUpdater : IUpdater
	{
		private readonly ObserverInputModel _observerModel;

		private readonly Transform _cameraTransform;

		private readonly Camera _camera;

		private float _fovLerp;

		public BattleObserverCameraUpdater(BattleScreenView battleScreenView, ObserverInputModel observerModel)
		{
		}

		public void Update()
		{
		}
	}
}
