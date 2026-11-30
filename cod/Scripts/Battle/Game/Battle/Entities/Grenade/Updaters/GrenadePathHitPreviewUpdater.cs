using Core;
using Core.Updater;
using Game.Battle.Entities.Grenade.Models;
using Game.Battle.Entities.Player.Camera;
using UnityEngine;

namespace Game.Battle.Entities.Grenade.Updaters
{
	public class GrenadePathHitPreviewUpdater : IUpdater
	{
		private const float _scale = 0.0015f;

		private readonly GrenadePathModel _pathModel;

		private readonly BattleCameraModel _cameraModel;

		private readonly Transform _preview;

		private readonly Camera _camera;

		private bool _isActive;

		public GrenadePathHitPreviewUpdater(GrenadePathModel pathModel, BattleCameraModel cameraModel, GrenadeViewDescriptions grenadeViewDescriptions, Camera camera, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}
	}
}
