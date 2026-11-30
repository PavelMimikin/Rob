using Core.Updater;
using Game.Battle.Entities.Player.Camera;
using Game.Battle.EntityModel.Player;
using Game.Global;
using Game.Global.DeviceScreen;
using Models.Models.HitBoxes;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using UnityEngine;

namespace Game.Battle.Entities.Player.BattleAssistance
{
	public class BattleAssistanceTargetsUpdater : IUpdater
	{
		private static readonly int _targetLayer;

		private static readonly int _layerMask;

		private const int _maxTargetsPerFrame = 3;

		private readonly DeviceScreenModel _deviceScreenModel;

		private readonly BattleCameraModel _battleCameraModel;

		private readonly BattleAssistanceModel _battleAssistanceModel;

		private readonly PlayerEntityModel _playerModel;

		private readonly AimAssistModel _aimAssistModel;

		private readonly AutoFireModel _autoFireModel;

		private readonly RaycastModel _raycastModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly Camera _camera;

		private readonly BattleAssistanceViewDescription _battleAssistanceViewDescription;

		private int _availableIndexesHash;

		private int _currentTargetIndex;

		public BattleAssistanceTargetsUpdater(GlobalModel globalModel, BattleModel battleModel, PlayerEntityModel playerModel, RaycastModel raycastModel, PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, Camera camera, BattleAssistanceViewDescription battleAssistanceViewDescription)
		{
		}

		public void Update()
		{
		}

		private void UpdateTarget(BattleAssistanceTargetModel battleAssistanceTarget, Vector3 playerPosition)
		{
		}

		private bool IsInScreen(Vector3 worldPosition)
		{
			return false;
		}

		private bool IsBetweenCameraAndPlayer(Vector3 worldPosition, Vector3 playerPosition)
		{
			return false;
		}

		private void UpdateTargetPoints(BattleAssistanceTargetModel battleAssistanceTarget)
		{
		}

		private void UpdateTargetPoint(BattleAssistanceTargetPointModel targetPoint)
		{
		}

		private bool IsPointInsideScreenCircle(BattleAssistanceTargetPointModel targetPoint, float circleRadius)
		{
			return false;
		}

		private void UpdateAimAssistTarget(BattleAssistanceTargetModel battleAssistanceTarget, AimAssistTargetModel aimAssistTargetModel)
		{
		}

		private void UpdateAutoFireTarget(BattleAssistanceTargetModel battleAssistanceTarget, AutoFireTargetModel autoFireTargetModel, Collider targetCollider, Vector3 playerPosition)
		{
		}

		private void UpdateScreenRect(BattleAssistanceTargetModel battleAssistanceTarget, Vector2 worldRectHalfSize, ref Rect rect)
		{
		}

		private bool IsScreenRectUnderAim(Rect rect)
		{
			return false;
		}

		private void UpdateReachableTargetPoints(BattleAssistanceTargetModel battleAssistanceTarget, Collider targetCollider, Vector3 playerPosition)
		{
		}

		private bool IsTargetPointReachableByRaycast(BattleAssistanceTargetPointModel targetPoint, Collider targetCollider, Vector3 playerPosition)
		{
			return false;
		}

		private bool IsReachableByUnityRaycast(Vector3 origin, Vector3 normalizedDirection, float distance, Collider targetCollider, Vector3 playerPosition)
		{
			return false;
		}

		private bool IsReachableByCustomPhysics(Vector3 origin, Vector3 normalizedDirection, float distance)
		{
			return false;
		}
	}
}
