using Core.Updater;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Rotation
{
	public class ThirdPersonPlayerRotationUpdater : IUpdater
	{
		private readonly Transform _rotationTransform;

		private readonly PlayerRotationInputModel _rotationInputModel;

		public ThirdPersonPlayerRotationUpdater(Transform rotationTransform, PlayerRotationInputModel rotationInputModel)
		{
		}

		public void Update()
		{
		}
	}
}
