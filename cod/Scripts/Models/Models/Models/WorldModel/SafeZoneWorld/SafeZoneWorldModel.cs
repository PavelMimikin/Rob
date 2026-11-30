using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Models.InVehicle;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsScene;
using Models.Models.Raycast;
using Models.Models.SphereCast;
using Models.Models.TransformModel;
using Models.Models.WorldEntities;
using Models.Models.WorldModel.SafeZoneWorld.Data;
using Models.Physics.PhysicsBodies;
using Models.References.Building;
using Models.References.Character;
using Models.References.HideObject;
using Models.References.Vehicle.Seat;

namespace Models.Models.WorldModel.SafeZoneWorld
{
	public class SafeZoneWorldModel
	{
		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly WorldEntitiesModel _worldEntitiesModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly SphereCastModel _sphereCastModel;

		private readonly RaycastModel _raycastModel;

		private readonly List<PhysicsBodyId> _dynamicQueryResult;

		private readonly List<PhysicsBodyId> _dynamicQueryObstaclesResult;

		private readonly List<PhysicsBodyId> _staticQueryResult;

		private readonly List<PhysicsBodyId> _staticQueryObstaclesResult;

		private readonly List<PhysicsBodyId> _waterZonesQueryResult;

		private readonly SafeZoneWarpPointData[] _warpPointsData;

		private readonly float[] _centerOfMassTransformMatrixData;

		private readonly float[] _pivotTransformMatrixData;

		private readonly SafeZoneKnockedDownObstacleData _safeZoneKnockedDownObstacleData;

		private const float _warpPointsAroundObstacleMaxCosToUnitY = 0.7f;

		private const float _warpPointsSearchGroundRaycastLength = 5f;

		private const float _verticalWarpRaycastLength = 2.5f;

		public SafeZoneWorldModel(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, PhysicsBodiesModel physicsBodiesModel, SphereCastModel sphereCastModel, RaycastModel raycastModel)
		{
		}

		public Vector3 FindSafeZonePivotPositionForKnockedDownCharacter(PhysicsBodyId bodyId, ITransformModel transform, PhysicsCharacterConfig physicsCharacter, bool canUseVerticalWarp)
		{
			return default(Vector3);
		}

		public Vector3 FindSafeZoneBodyPositionForVehicleLeaveCharacter(PhysicsCharacterConfig physicsCharacter, ITransformModel transform, InVehicleModel inVehicleModel, int flags)
		{
			return default(Vector3);
		}

		public Vector3 FindSafeZonePivotPositionForHideObjectLeaveCharacter(PhysicsBodyId bodyId, PhysicsCharacterConfig physicsCharacter, LocationHideObjectDescription hideObject, Span<float> hideObjectTransformMatrix)
		{
			return default(Vector3);
		}

		public Vector3 FindSafeZonePivotPositionForResetBuildingCharacter(PhysicsCharacterConfig physicsCharacter, LocationBuildingDescription locationBuildingDescription)
		{
			return default(Vector3);
		}

		private bool FindObstacleForBattleCharacter(PhysicsBodyId ignoreBodyId, float capsulePositionX, float capsulePositionY, float capsulePositionZ, float capsuleLength, float capsuleRadius, SafeZoneKnockedDownObstacleData obstacle, bool includeDynamicObstacles, bool includeStaticObstacles)
		{
			return false;
		}

		private int CalculatePotentialSafeZoneWarpPointsAroundObstacle(SafeZoneKnockedDownObstacleData obstacle, Span<float> obstacleCenterOfMassTransformMatrix, float halfPointSize, float warpFromPositionX, float warpFromPositionY, float warpFromPositionZ, float supportPointX, float supportPointY, float supportPointZ, SafeZoneWarpPointData[] warpPointsData)
		{
			return 0;
		}

		private int CalculatePotentialSafeZoneWarpPointsForLeaveVehicle(IReadOnlyDictionary<VehicleSeatSlotDescription, VehicleSeatDescription> seats, VehicleSeatSlotDescription mostPrioritySeatSlot, Span<float> vehiclePivotTransformMatrix, float verticalLocalCenterFromGroundInRestRelativeToPivot, [In][IsReadOnly] ref Vector3 boundingBoxPosition, [In][IsReadOnly] ref Vector3 boundingBoxSize, float halfPointSize, SafeZoneWarpPointData[] warpPointsData, int flags)
		{
			return 0;
		}

		private int FindFreeSafeZoneWarpPoint(int warpPointsCount, SafeZoneWarpPointData[] warpPointsData, float halfPointSize, [In][IsReadOnly] ref Vector3 supportPoint, HashSet<PhysicsBodyId> ignoreBodyIds, PhysicsCharacterConfig physicsCharacter, bool useWaterCorrection)
		{
			return 0;
		}

		public bool IsSafeZoneFromVehiclesByBoundingBox([In][IsReadOnly] ref Vector3 boundingBoxPosition, [In][IsReadOnly] ref Quaternion boundingBoxOrientation, [In][IsReadOnly] ref Vector3 boundingBoxSize, PhysicsBodyId ignoreBodyId)
		{
			return false;
		}
	}
}
