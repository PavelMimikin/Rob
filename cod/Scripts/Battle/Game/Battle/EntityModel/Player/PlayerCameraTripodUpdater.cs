using Cinemachine;
using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Game.Battle.EntityModel.BattleCharacter.Crouch;
using Models.Models.PrimitiveModel;
using Models.References.Character;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerCameraTripodUpdater : IUpdater
	{
		private readonly CharacterCrouchModel _crouchModel;

		private readonly PlayerCameraModel _playerCameraModel;

		private readonly IPrimitiveModel<bool> _isLeftShoulderView;

		private readonly BattleCharacterConfig _config;

		private readonly Cinemachine3rdPersonFollow[] _cameraFollows;

		public PlayerCameraTripodUpdater(CharacterCrouchModel crouchModel, PlayerCameraModel playerCameraModel, IPrimitiveModel<bool> isLeftShoulderView, BattleCharacterConfig config, params Cinemachine3rdPersonFollow[] cameraFollows)
		{
		}

		public void Update()
		{
		}
	}
}
