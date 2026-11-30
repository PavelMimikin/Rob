using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.Role;
using UnityEngine;

namespace Game.Battle.EntityModel.Player
{
	public class InVehicleCharacterVisibleUpdater : IUpdater
	{
		private readonly BattleCameraModel _cameraModel;

		private readonly CharacterInVehiclesModel _charactersInVehiclesModel;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly float _characterInVehicleVisibleDistanceSqr;

		private readonly float _characterInVehicleUnVisibleDistanceSqr;

		private readonly RaycastHit[] _resultsBuffer;

		private readonly int _layerMask;

		public InVehicleCharacterVisibleUpdater(BattleModel battleModel, CharacterRoleViewDescriptions characterRoleViewDescriptions)
		{
		}

		public void Update()
		{
		}

		private bool IsVehicleCharacterVisible(int vehicleId, int characterId, Vector3 playerPosition)
		{
			return false;
		}

		private bool IsRaycastVehicleCharacter(Vector3 from, Vector3 to, Vector3 playerPosition)
		{
			return false;
		}

		private Vector3 GetPlayerPos()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector3);
		}
	}
}
