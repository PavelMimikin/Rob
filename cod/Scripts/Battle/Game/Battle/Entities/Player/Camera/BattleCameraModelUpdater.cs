using Cinemachine;
using Core.Updater;
using UnityEngine;

namespace Game.Battle.Entities.Player.Camera
{
	public class BattleCameraModelUpdater : IUpdater
	{
		private readonly BattleCameraModel _model;

		private readonly Transform _camera;

		private readonly Cinemachine3rdPersonFollow _characterFollowCamera;

		public BattleCameraModelUpdater(BattleCameraModel model, Transform camera, Cinemachine3rdPersonFollow characterFollowCamera)
		{
		}

		public void Update()
		{
		}
	}
}
