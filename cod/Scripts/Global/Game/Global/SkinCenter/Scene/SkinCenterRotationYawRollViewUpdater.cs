using Core.Updater;
using Game.Global.CustomizeScene;
using UnityEngine;

namespace Game.Global.SkinCenter.Scene
{
	public class SkinCenterRotationYawRollViewUpdater : IUpdater
	{
		private readonly CustomizeSceneRotationModel _yawRotationModel;

		private readonly CustomizeSceneRotationModel _rollRotationModel;

		private readonly Transform _transform;

		private float _lastYawRotation;

		private float _lastRollRotation;

		public SkinCenterRotationYawRollViewUpdater(CustomizeSceneRotationModel yawRotationModel, CustomizeSceneRotationModel rollRotationModel, Transform transform)
		{
		}

		public void Update()
		{
		}

		private void UpdateRotation()
		{
		}
	}
}
