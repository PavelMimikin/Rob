using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.HitBox.Data;
using Models.HitBox.Interpolation.Collection;
using Models.Models.BattleCharacterCamera;
using Models.Models.Crouch;
using Models.Models.EventModel;
using Models.Models.Fire;
using Models.Models.HitBoxes;
using Models.Models.LookDirection;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.Random;
using Models.Models.Raycast;
using Models.Models.ShotArgs;
using Models.Models.ShotInterpolation;
using Models.Models.Snapshots;
using Models.Models.SphereCast;
using Models.Models.WeaponModel;
using Models.Models.WeaponSpreadArgs;
using Models.Physics.PhysicsBodies;
using Models.Physics.Scene;
using Models.Physics.Utils;
using Models.References;
using Models.References.Character;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"shotEvent", "lookDirectionModel", "shotInterpolation", "fire", "random", "shotArgs", "weaponSpreadArgs", "weapon", "bodyId", "crouchModel",
		"description", "indexRollback", "camera", "aimMode", null, null, null, null, null, null,
		null
	})]
	public class ShotArgsSystem : System<ValueTuple<IEventModel, LookDirectionModel, ShotInterpolationModel, FireModel, RandomModel, ShotArgsModel, WeaponSpreadArgsModel, ValueTuple<IWeaponModel, PhysicsBodyId, CrouchModel, BattleCharacterConfig, IPrimitiveModel<long>, BattleCharacterCameraModel, IPrimitiveModel<AimModeDescription>>>>
	{
		private static float _eps;

		private readonly HitBoxesModel _hitBoxesModel;

		private readonly SnapshotsModel<PhysicsData> _physicsSnapshots;

		private readonly RaycastModel _raycastModel;

		private readonly IInterpolatedHitBoxes _interpolatedHitBoxes;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly RaycastResult _raycastResult;

		private readonly SphereCastModel _sphereCastModel;

		public ShotArgsSystem(PhysicsSceneModel physicsSceneModel, HitBoxesModel hitBoxesModel, SnapshotsModel<PhysicsData> physicsSnapshots, RaycastModel raycastModel, IInterpolatedHitBoxes interpolatedHitBoxes, SphereCastModel sphereCastModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		private HitBoxesData GetHitBoxesData(long simulatedTickIndex, long shotSimulatedTimeOffset, long tickPeriod)
		{
			return null;
		}

		private PhysicsData GetPhysicsData(long tickIndex)
		{
			return null;
		}

		private Vector3 GetShotDirection(PhysicsData physicsData, HitBoxesData hitBoxesData, Vector3 lookDirection, Vector3 cameraPosition, Vector3 shotPosition, PhysicsBodyId bodyId, float range, float blockableRange, float shotStartOffsetFromCamera, out bool isMissCast)
		{
			isMissCast = default(bool);
			return default(Vector3);
		}

		private Vector3 ApplySpreadToShotDirection(RandomModel random, Vector3 lookDirection, float spread, out float spreadX, out float spreadY, out Vector3 spreadBasisX, out Vector3 spreadBasisY)
		{
			spreadX = default(float);
			spreadY = default(float);
			spreadBasisX = default(Vector3);
			spreadBasisY = default(Vector3);
			return default(Vector3);
		}

		private void SpreadDirection(Vector3 spreadBasisZ, out Vector3 spreadBasisX, out Vector3 spreadBasisY)
		{
			spreadBasisX = default(Vector3);
			spreadBasisY = default(Vector3);
		}

		private float RandomizeSpread(float maxSpread, RandomModel random)
		{
			return 0f;
		}
	}
}
