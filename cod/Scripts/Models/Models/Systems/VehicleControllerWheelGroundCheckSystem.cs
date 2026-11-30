using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.System;
using Framework.Ecs.Tick;
using Models.Models.PhysicsAwakeObserver;
using Models.Models.PhysicsBodies;
using Models.Models.PhysicsDebug.Models.PhysicsDebugEnabled;
using Models.Models.PhysicsScene;
using Models.Models.PrimitiveModel;
using Models.Models.TickDataModels.Vehicle;
using Models.Models.TickDataModels.Vehicle.Wheel;
using Models.Models.VehicleWheelsGroundCheckModels;
using Models.Physics.Collections.Data;
using Models.Physics.PhysicsBodies;
using Models.Physics.RigidBodies.Data;
using Models.Physics.Shapes.Data;
using Models.Physics.Shapes.Data.Hull;
using Models.Physics.StaticBodies.Data;
using Models.Physics.StaticShapes.Data;

namespace Models.Systems
{
	[TupleElementNames(new string[]
	{
		"id", "bodyId", "linksTickData", "sleepTickData", "physicsAwakeObserver", "wheels", "isPartialPrediction", "isServer", "wheelLink", "wheelGround",
		"primitive", null
	})]
	public abstract class VehicleControllerWheelGroundCheckSystem : System<ValueTuple<int, PhysicsBodyId, VehicleLinksTickDataModel, VehicleSleepTickDataModel, PhysicsAwakeObserverModel, ValueTuple<VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, IPrimitiveModel<byte>>[], bool, ValueTuple<bool>>>
	{
		private class GroundInfoCalculationInput
		{
			public float RayDirectionX;

			public float RayDirectionY;

			public float RayDirectionZ;

			public int RaysCount;

			public GroundInfoCalculationRayInput[] Rays;

			public GroundInfoCalculationInput(int capacity = 4)
			{
			}
		}

		private struct GroundInfoCalculationRayInput
		{
			public float RayFromX;

			public float RayFromY;

			public float RayFromZ;

			public float RayDistance;
		}

		private class GroundInfoCalculationOutput
		{
			public GroundInfoCalculationRayOutput[] Rays;

			public GroundInfoCalculationOutput(int capacity = 4)
			{
			}
		}

		private struct GroundInfoCalculationRayOutput
		{
			public bool GroundFound;

			public PhysicsBodyId GroundBodyId;

			public float GroundContactNormalX;

			public float GroundContactNormalY;

			public float GroundContactNormalZ;

			public float GroundContactDistance;

			public byte GroundContactSurfaceType;
		}

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly PhysicsBodiesModel _physicsBodiesModel;

		private readonly PhysicsDebugEnabledModel _physicsDebugEnabledModel;

		private const float _trianglesRaycastEps = 0.001f;

		private const int _terrainRaycastIterationLimit = 8;

		private readonly List<PhysicsBodyId> _overlapsQueryBodiesResult;

		private const int _ignoreBodyTypeFilter = 268;

		private readonly GroundInfoCalculationInput _groundInfoCalculationInput;

		private readonly GroundInfoCalculationOutput _groundInfoCalculationOutput;

		private readonly List<PhysicsBodyId> _transparentBodies;

		protected VehicleControllerWheelGroundCheckSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel)
			: base(0)
		{
		}

		protected override void Tick(ITick tick)
		{
		}

		protected abstract void DebugLogGroundFound(int entityId, int wheelIndex, VehicleWheelGroundTickDataModel wheelGroundTickData);

		protected abstract void DebugLogGroundNotFound(int entityId, int wheelIndex);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool ShouldIgnoreBakedBody(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool ShouldIgnoreRuntimeBody(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private bool IsTransparentBody(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId)
		{
			return false;
		}

		private void CalculateGroundInfoVsRuntimeBody(PhysicsShapesData shapes, GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref RigidBodyData body)
		{
		}

		private void CalculateGroundInfoVsBakedBody(PhysicsStaticShapesData staticShapes, GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref StaticBodyData body)
		{
		}

		private void CalculateGroundInfoVsBox(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref RigidBodyData body, [In][IsReadOnly] ref BoxShapeData box)
		{
		}

		private void CalculateGroundInfoVsStaticBox(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref StaticBoxShapeData box)
		{
		}

		private void CalculateGroundInfoVsBoxShape(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 bodyPosition, [In][IsReadOnly] ref Quaternion bodyOrientation, float boxWidth, float boxHeight, float boxLength, byte boxSurfaceType)
		{
		}

		private void CalculateGroundInfoVsTerrain(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref RigidBodyData body, [In][IsReadOnly] ref TerrainShapeData terrain)
		{
		}

		private bool CalculateGroundInfoVsTerrainTriangle(ref VehicleWheelsGroundCheckTerrainTriangleRaycastData data)
		{
			return false;
		}

		private void CalculateGroundInfoVsTriangle(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref TriangleShapeData triangle)
		{
		}

		private void CalculateGroundInfoVsStaticTriangle(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref StaticTriangleShapeData triangle)
		{
		}

		private void CalculateGroundInfoVsTriangleShape(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 worldPositionA, [In][IsReadOnly] ref Vector3 worldPositionB, [In][IsReadOnly] ref Vector3 worldPositionC, byte surfaceType)
		{
		}

		private void CalculateGroundInfoVsCapsule(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref RigidBodyData body, [In][IsReadOnly] ref CapsuleShapeData capsule)
		{
		}

		private void CalculateGroundInfoVsStaticCapsule(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref StaticCapsuleShapeData capsule)
		{
		}

		private void CalculateGroundInfoVsCapsuleShape(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 bodyPosition, [In][IsReadOnly] ref Vector3 capsuleUp, float capsuleLength, float capsuleRadius, byte capsuleSurfaceType)
		{
		}

		private void CalculateGroundInfoVsHull(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref RigidBodyData body, [In][IsReadOnly] ref RuntimeHullShapeData hull, PhysicsLinkedListData<HullShapeData> hullData)
		{
		}

		private void CalculateGroundInfoVsStaticHull(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref StaticHullShapeData hull, PhysicsLinkedListData<HullShapeData> hullData)
		{
		}

		private void CalculateGroundInfoVsHullShape(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, PhysicsBodyId bodyId, [In][IsReadOnly] ref Vector3 bodyPosition, [In][IsReadOnly] ref Quaternion bodyOrientation, [In][IsReadOnly] ref HullShapeData hull, byte hullSurfaceType)
		{
		}

		private void PrepareGroundInfoCalculationData(GroundInfoCalculationInput input, GroundInfoCalculationOutput output, VehicleLinksTickDataModel linksTickData, [TupleElementNames(new string[] { "wheelLinkTickData", "wheelGroundTickData", null })] ValueTuple<VehicleWheelLinkTickDataModel, VehicleWheelGroundTickDataModel, IPrimitiveModel<byte>>[] wheels)
		{
		}

		private void UpdateGroundInfoCalculationData(GroundInfoCalculationInput input, GroundInfoCalculationOutput output)
		{
		}
	}
}
