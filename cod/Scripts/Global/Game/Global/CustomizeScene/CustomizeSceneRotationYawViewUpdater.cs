using Core.Updater;
using UnityEngine;

namespace Game.Global.CustomizeScene
{
	public class CustomizeSceneRotationYawViewUpdater : IUpdater
	{
		private readonly CustomizeSceneRotationModel _rotationModel;

		private readonly Transform _view;

		private float _lastRotation;

		public CustomizeSceneRotationYawViewUpdater(CustomizeSceneRotationModel rotationModel, Transform view)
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
