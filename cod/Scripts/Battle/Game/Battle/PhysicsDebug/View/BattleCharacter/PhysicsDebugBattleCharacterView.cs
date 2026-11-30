using Content.Disposable;
using Game.Battle.EntityModel.BattleCharacter.Views;
using Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Data;
using Game.Battle.PhysicsDebug.Utils.ManifoldPoints.Model;
using UnityEngine;

namespace Game.Battle.PhysicsDebug.View.BattleCharacter
{
	public class PhysicsDebugBattleCharacterView : MonoBehaviour
	{
		public Vector3 LinearVelocity;

		public float LinearVelocityMagnitude;

		[Space]
		public string MovementType;

		[Space]
		public Vector2 MoveInput;

		public Vector3 LookInput;

		[Space]
		public string AirVelocityYMovementType;

		public float AirVelocityY;

		public float AirIntegratedVelocityY;

		[Space]
		public bool AirVelocityYChangeEvent;

		public float AirVelocityYChangeEventOldValue;

		public float AirVelocityYChangeEventNewValue;

		public bool VelocityYWaterSoftCollisionCorrection;

		public float AirVelocityYChangeEventDiff;

		[Space]
		public bool AirVelocityYChangeByObstacleEvent;

		public float AirVelocityYChangeByObstacleEventOldValue;

		public float AirVelocityYChangeByObstacleEventNewValue;

		public float AirVelocityYChangeByObstacleEventDiff;

		[Space]
		public bool FallDamageTrackActive;

		public float FallDamageTrackStartPositionY;

		public float FallDamageTrackStopDistance;

		[Space]
		public PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastView GroundAndWaterCheckBySphereCastData;

		public PhysicsDebugBattleCharacterWaterView WaterData;

		public PhysicsDebugBattleCharacterHeightAboveWaterView HeightAboveWaterData;

		public PhysicsDebugBattleCharacterWaterCheckByCollisionsView WaterCheckByCollisionsData;

		public PhysicsDebugCharacterControllerInputVelocitySystemView CharacterControllerInputVelocitySystemData;

		[Space]
		public PhysicsDebugManifoldData ManifoldsData;

		[Space]
		public readonly PhysicsDebugManifoldPointsModel Manifolds;

		[Space]
		public IDisposableContent<BattleCharacterEntityView> BattleCharacterEntityView;

		private void OnDrawGizmosSelected()
		{
		}
	}
}
