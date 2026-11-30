using Cinemachine;
using CinemachineTPSO;
using Core.Updater;
using Game.Battle.Cars;
using Game.Battle.EntityModel.BattleCharacter.Movement;
using Game.Battle.EntityModel.Player;
using Game.Battle.EntityModel.Player.Weapon;
using Game.Battle.Equipment.ThrowableItem;
using Game.Battle.Equipment.UsableItem;
using Models.Models.BattleCharacter;

namespace Game.Battle.PlayerCameraType
{
	public class PlayerActiveCameraUpdater : IUpdater
	{
		private const float MinVelocityLen = 0.06f;

		private readonly IBattleEntitiesModel _battleEntities;

		private readonly MixingCameraBlendModel _blendModel;

		private readonly CinemachineVirtualCamera _armed;

		private readonly CinemachineVirtualCamera _helicopter;

		private readonly CinemachineVirtualCamera _emotion;

		private readonly CinemachineVirtualCamera _hiding;

		private readonly CinemachineVirtualCamera _sprint;

		private readonly CinemachineVirtualCamera _closeToGround;

		private readonly CinemachineVirtualCamera _knockout;

		private readonly CinemachineVirtualCamera _water;

		private readonly CarCameraView _carCamera;

		private readonly BattleCharacterModel _player;

		private readonly CharacterVelocityModel _velocity;

		private readonly SelectedItemModel _selectedItemModel;

		private readonly UsableItemViewDescriptions _usableItemViewDescriptions;

		private readonly ThrowableItemViewDescriptions _throwableItemViewDescriptions;

		private readonly PlayerCameraTypeModel _playerCameraTypeModel;

		private bool _isSprinting;

		public PlayerActiveCameraUpdater(IBattleEntitiesModel battleEntities, PlayerEntityModel player, BattleModel battleModel, BattleScreenView battleView, BattleScreenContent content)
		{
		}

		public void Update()
		{
		}

		private CinemachineVirtualCameraBase GetTargetCamera(CameraType targetCameraType)
		{
			return null;
		}

		private CameraType GetTargetCameraType()
		{
			return CameraType.None;
		}
	}
}
