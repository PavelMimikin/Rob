using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ClientCore.Models.VehiclesCollisionsModel;
using ClientCore.Prediction;
using Core.Updater;
using Game.Battle.EntityModel.Vehicles;
using Models.MathUtils;
using Models.Models.PhysicsScene;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.Types;
using Models.Physics.Utils;

namespace Game.Battle.Entities.Vehicles.Updaters
{
	public class VehiclesSearchCollisionPointsUpdater : IUpdater
	{
		private struct VehiclesSearchItemData
		{
			public float SqrDistanceToPointOfView;

			public PhysicsBodyId BodyId;

			public Vector3 CenterOfMassPosition;

			public Quaternion CenterOfMassOrientation;

			public Vector3 LinearVelocity;

			public Vector3 AngularVelocity;

			public Vector3 BoundingBoxPosition;

			public Quaternion BoundingBoxOrientation;

			public Vector3 BoundingBoxSize;

			public int CenterOfMassTransformMatrixPointer;
		}

		private struct VehicleShapeCacheItemData
		{
			public Vector3 Position;

			public Quaternion Orientation;

			public ShapeType ShapeType;

			public int ShapeId;
		}

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly PredictionSimulationModel _predictionSimulationModel;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly IVehiclesCollisionsModel _vehiclesCollisionsModel;

		private readonly bool _enableDebug;

		private readonly byte _vehicleSurfaceType;

		private readonly PhysicsListData<VehiclesSearchItemData> _vehicles;

		private readonly Dictionary<PhysicsBodyId, int> _bodyIdToVehicleIndex;

		private float[] _vehiclesCenterOfMassTransformMatricesCache;

		private readonly PhysicsListData<VehicleShapeCacheItemData> _vehicleShapesCache;

		private readonly List<PhysicsBodyId> _bodiesQueryResult;

		private readonly HashSet<ValueTuple<PhysicsBodyId, PhysicsBodyId>> _vehicleVsVehicleManifoldsUsed;

		private readonly float _searchSqrRadius;

		private readonly int _maxVehiclesCount;

		private readonly float _terrainFilterCos;

		private readonly ManifoldPoint[] _manifolds;

		private const int _matrixSize = 16;

		private const int _queryExcludeFilter = 256;

		public VehiclesSearchCollisionPointsUpdater(IBattleEntitiesModel battleEntitiesModel, PredictionSimulationModel predictionSimulationModel, PhysicsSceneModel physicsSceneModel, IVehiclesCollisionsModel vehiclesCollisionsModel, VehiclesCollisionPointsViewDescription settings, bool enableDebug = false, byte vehicleSurfaceType = 10, int vehiclesCapacity = 32, int vehiclesShapesCacheCapacity = 4)
		{
		}

		public void Update()
		{
		}

		private void ClearOldContactsForVehiclesWithoutPrediction()
		{
		}

		private Vector3 GetPointOfView()
		{
			return default(Vector3);
		}

		private void FindAllNotPredictedVehiclesFromPointOfViewInRadius([In][IsReadOnly] ref Vector3 pointOfView)
		{
		}

		private void SortVehiclesByDistanceAndLimitByMaxVehiclesCount()
		{
		}

		private void CalculateVehiclesTransforms()
		{
		}

		private void CalculateVehiclesContactPoints()
		{
		}

		private void DebugPointOfView([In][IsReadOnly] ref Vector3 pointOfView)
		{
		}

		private void DebugVehiclesList()
		{
		}

		private void DebugBoundingBox([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, [In][IsReadOnly] ref Vector3 size)
		{
		}

		private void DebugAABB([In][IsReadOnly] ref AABB aabb)
		{
		}
	}
}
