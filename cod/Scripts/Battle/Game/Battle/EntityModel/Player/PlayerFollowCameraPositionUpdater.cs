using Core.Updater;
using Game.Battle.Entities.Player.Models;
using Models.Models.BattleCharacterStateModel;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerFollowCameraPositionUpdater : IUpdater
	{
		private readonly Transform _cameraFollow;

		private readonly PlayerCameraModel _cameraModel;

		private readonly IBattleCharacterStateModel _state;

		private BattleCharacterState _oldState;

		private Vector3 _oldPosition;

		public PlayerFollowCameraPositionUpdater(Transform cameraFollow, PlayerCameraModel cameraModel, IBattleCharacterStateModel state)
		{
		}

		public void Update()
		{
		}
	}
}
