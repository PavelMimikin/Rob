using Core.Updater;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.EntityModel.Car;
using Game.Battle.Ui.Look;
using Models.Models.CarDriveInput;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class TouchThirdPersonCarCameraRotationUpdater : IUpdater
	{
		private readonly BattleCharacterEntityView _battleCharacterEntityView;

		private readonly LookView _lookView;

		private readonly PlayerCameraViewDescriptions _playerCameraViewDescriptions;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PlayerRotationInputModel _rotationInputModel;

		private readonly PlayerMovementInputModel _movementInputModel;

		private readonly PlayerInVehicleModel _playerInVehicleModel;

		private float _delayTimer;

		private Quaternion _cachedRotation;

		private CarEntityModel _cachedCarEntityModel;

		private CarDriveInputModel CarInputModel
		{
			get
			{
				return null;
			}
		}

		public TouchThirdPersonCarCameraRotationUpdater(BattleCharacterEntityView battleCharacterEntityView, LookView lookView, PlayerRotationInputModel rotationInputModel, PlayerMovementInputModel movementInputModel, PlayerCameraViewDescriptions playerCameraViewDescriptions, PlayerInVehicleModel playerInVehicleModel, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Update()
		{
		}

		private void Reset()
		{
		}

		private void SetRotation(float targetAngleY)
		{
		}
	}
}
