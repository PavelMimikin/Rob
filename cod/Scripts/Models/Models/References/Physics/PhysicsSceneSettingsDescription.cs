using System.Runtime.CompilerServices;
using Models.Physics.Rules;
using Models.Physics.Types;

namespace Models.References.Physics
{
	public class PhysicsSceneSettingsDescription
	{
		public const int SleepTicksCount = 40;

		public const float SleepLinearVelocityThreshold = 0.15f;

		public const float SleepLinearVelocitySqrThreshold = 0.0225f;

		public const float SleepAngularVelocityThreshold = 0.15f;

		public const float SleepAngularVelocitySqrThreshold = 0.0225f;

		public const float AwakeContactPositionDiffEps = 0.1f;

		public const float AwakeContactPositionDiffSqrEps = 0.010000001f;

		public const float AwakeContactNormalDotDiffEps = 0.01f;

		public const float AwakeContactDistanceDiffEps = 0.01f;

		public const int SolverStartIslandCapacity = 8;

		public const int SolverStartBodiesCapacity = 32;

		public const int SolverStartContactsCapacity = 32;

		public const int SolverStartStaticContactsCapacity = 32;

		public const int SolverStartFrictionStaticContactsCapacity = 32;

		public const int SolverStartDynamicContactsCapacity = 32;

		public const int SolverStartJointsCapacity = 32;

		public const int NarrowPhasePCMMaxPointsCount = 4;

		public const float NarrowPhasePCMLoseContactDistance = 0.05f;

		public const float NarrowPhasePCMLoseContactSqrDistance = 0.0025000002f;

		public const float NarrowPhasePCMLoseContactNormalDot = 0.98f;

		public const float NarrowPhasePCMSamePointSqrDistance = 0.01f;

		public const float NarrowPhasePCMDepthAlignDistance = 0.001f;

		public const float NarrowPhasePCMDepthAlignNormalDot = 0.98f;

		[CompilerGenerated]
		private readonly ShapeType _003CPlayerShapeType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CPlayerMinLinearVelocitySqr_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CPlayerMinAngularVelocitySqr_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CActivityThreshold_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CManifoldMargin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CNarrowPhaseMaxContactPointsForSingleManifoldQuery_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSolverMinRestitutionVelocity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSolverAllowedPenetration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSolverStopConditionCorrectiveImpulse_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSolverDefaultBaumgarteStabilizationErrorCorrection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSolverPlayersBaumgarteStabilizationErrorCorrection_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CSolverIterationsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CRegularGridNodeSize_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBakedStaticTreeStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBakedStaticBoxShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBakedStaticTriangleShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBakedStaticCapsuleShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBakedStaticHullShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBakedStaticHullDataStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBakedStaticBodiesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticTreeStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticPlayerShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticSphereShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticBoxShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticRoundedBoxShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticTriangleShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticCapsuleShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticHullShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticHullDataStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticTerrainShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticCompoundShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticShapesLocalTransformIdsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticShapesCompoundItemsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeStaticBodiesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicRegularGridItemsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicRegularGridLinksStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicPlayerShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicSphereShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicBoxShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicRoundedBoxShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicTriangleShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicCapsuleShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicHullShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicHullDataStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicTerrainShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicCompoundShapesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicShapesLocalTransformIdsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicShapesCompoundItemsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRuntimeDynamicBodiesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CDistanceNormalConstraintsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CLinearVelocityLimitationConstraintsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CStaticContactConstraintsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CBroadPhaseContactsDataStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CNarrowPhaseContactsDataStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CNarrowPhaseContactCachesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIslandsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIslandBodiesStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CIslandContactsStartCapacity_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPhysicsRules _003CRules_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PhysicsSceneSettingsDescription _003CShooter_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PhysicsSceneSettingsDescription _003CPrison_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PhysicsSceneSettingsDescription _003CHub_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PhysicsSceneSettingsDescription _003CDebug_003Ek__BackingField;

		public ShapeType PlayerShapeType
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerShapeType_003Ek__BackingField;
			}
		}

		public float PlayerMinLinearVelocitySqr
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerMinLinearVelocitySqr_003Ek__BackingField;
			}
		}

		public float PlayerMinAngularVelocitySqr
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerMinAngularVelocitySqr_003Ek__BackingField;
			}
		}

		public float ActivityThreshold
		{
			[CompilerGenerated]
			get
			{
				return _003CActivityThreshold_003Ek__BackingField;
			}
		}

		public float ManifoldMargin
		{
			[CompilerGenerated]
			get
			{
				return _003CManifoldMargin_003Ek__BackingField;
			}
		}

		public int NarrowPhaseMaxContactPointsForSingleManifoldQuery
		{
			[CompilerGenerated]
			get
			{
				return _003CNarrowPhaseMaxContactPointsForSingleManifoldQuery_003Ek__BackingField;
			}
		}

		public float SolverMinRestitutionVelocity
		{
			[CompilerGenerated]
			get
			{
				return _003CSolverMinRestitutionVelocity_003Ek__BackingField;
			}
		}

		public float SolverAllowedPenetration
		{
			[CompilerGenerated]
			get
			{
				return _003CSolverAllowedPenetration_003Ek__BackingField;
			}
		}

		public float SolverStopConditionCorrectiveImpulse
		{
			[CompilerGenerated]
			get
			{
				return _003CSolverStopConditionCorrectiveImpulse_003Ek__BackingField;
			}
		}

		public float SolverDefaultBaumgarteStabilizationErrorCorrection
		{
			[CompilerGenerated]
			get
			{
				return _003CSolverDefaultBaumgarteStabilizationErrorCorrection_003Ek__BackingField;
			}
		}

		public float SolverPlayersBaumgarteStabilizationErrorCorrection
		{
			[CompilerGenerated]
			get
			{
				return _003CSolverPlayersBaumgarteStabilizationErrorCorrection_003Ek__BackingField;
			}
		}

		public int SolverIterationsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CSolverIterationsCount_003Ek__BackingField;
			}
		}

		public float RegularGridNodeSize
		{
			[CompilerGenerated]
			get
			{
				return _003CRegularGridNodeSize_003Ek__BackingField;
			}
		}

		public int BakedStaticTreeStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CBakedStaticTreeStartCapacity_003Ek__BackingField;
			}
		}

		public int BakedStaticBoxShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CBakedStaticBoxShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int BakedStaticTriangleShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CBakedStaticTriangleShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int BakedStaticCapsuleShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CBakedStaticCapsuleShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int BakedStaticHullShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CBakedStaticHullShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int BakedStaticHullDataStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CBakedStaticHullDataStartCapacity_003Ek__BackingField;
			}
		}

		public int BakedStaticBodiesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CBakedStaticBodiesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticTreeStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticTreeStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticPlayerShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticPlayerShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticSphereShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticSphereShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticBoxShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticBoxShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticRoundedBoxShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticRoundedBoxShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticTriangleShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticTriangleShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticCapsuleShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticCapsuleShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticHullShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticHullShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticHullDataStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticHullDataStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticTerrainShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticTerrainShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticCompoundShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticCompoundShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticShapesLocalTransformIdsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticShapesLocalTransformIdsStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticShapesCompoundItemsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticShapesCompoundItemsStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeStaticBodiesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeStaticBodiesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicRegularGridItemsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicRegularGridItemsStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicRegularGridLinksStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicRegularGridLinksStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicPlayerShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicPlayerShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicSphereShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicSphereShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicBoxShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicBoxShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicRoundedBoxShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicRoundedBoxShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicTriangleShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicTriangleShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicCapsuleShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicCapsuleShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicHullShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicHullShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicHullDataStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicHullDataStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicTerrainShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicTerrainShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicCompoundShapesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicCompoundShapesStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicShapesLocalTransformIdsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicShapesLocalTransformIdsStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicShapesCompoundItemsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicShapesCompoundItemsStartCapacity_003Ek__BackingField;
			}
		}

		public int RuntimeDynamicBodiesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CRuntimeDynamicBodiesStartCapacity_003Ek__BackingField;
			}
		}

		public int DistanceNormalConstraintsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CDistanceNormalConstraintsStartCapacity_003Ek__BackingField;
			}
		}

		public int LinearVelocityLimitationConstraintsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CLinearVelocityLimitationConstraintsStartCapacity_003Ek__BackingField;
			}
		}

		public int StaticContactConstraintsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CStaticContactConstraintsStartCapacity_003Ek__BackingField;
			}
		}

		public int BroadPhaseContactsDataStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CBroadPhaseContactsDataStartCapacity_003Ek__BackingField;
			}
		}

		public int NarrowPhaseContactsDataStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CNarrowPhaseContactsDataStartCapacity_003Ek__BackingField;
			}
		}

		public int NarrowPhaseContactCachesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CNarrowPhaseContactCachesStartCapacity_003Ek__BackingField;
			}
		}

		public int IslandsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CIslandsStartCapacity_003Ek__BackingField;
			}
		}

		public int IslandBodiesStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CIslandBodiesStartCapacity_003Ek__BackingField;
			}
		}

		public int IslandContactsStartCapacity
		{
			[CompilerGenerated]
			get
			{
				return _003CIslandContactsStartCapacity_003Ek__BackingField;
			}
		}

		public IPhysicsRules Rules
		{
			[CompilerGenerated]
			get
			{
				return _003CRules_003Ek__BackingField;
			}
		}

		public static PhysicsSceneSettingsDescription Shooter
		{
			[CompilerGenerated]
			get
			{
				return _003CShooter_003Ek__BackingField;
			}
		}

		public static PhysicsSceneSettingsDescription Prison
		{
			[CompilerGenerated]
			get
			{
				return _003CPrison_003Ek__BackingField;
			}
		}

		public static PhysicsSceneSettingsDescription Hub
		{
			[CompilerGenerated]
			get
			{
				return _003CHub_003Ek__BackingField;
			}
		}

		public static PhysicsSceneSettingsDescription Debug
		{
			[CompilerGenerated]
			get
			{
				return _003CDebug_003Ek__BackingField;
			}
		}

		private PhysicsSceneSettingsDescription(float manifoldMargin, ShapeType playerShapeType, int broadPhaseContactsDataStartCapacity, int islandsStartCapacity, int islandBodiesStartCapacity, int islandContactsStartCapacity, float solverMinRestitutionVelocity, float solverAllowedPenetration, float solverDefaultBaumgarteStabilizationErrorCorrection, float solverPlayersBaumgarteStabilizationErrorCorrection, int solverIterationsCount, float playerMinLinearVelocitySqr, float playerMinAngularVelocitySqr, int linearVelocityLimitationConstraintsStartCapacity, int distanceNormalConstraintsStartCapacity, float solverStopConditionCorrectiveImpulse, int staticContactConstraintsStartCapacity, float regularGridNodeSize, int narrowPhaseContactsDataStartCapacity, int narrowPhaseMaxContactPointsForSingleManifoldQuery, float activityThreshold, int narrowPhaseContactCachesStartCapacity, int bakedStaticTreeStartCapacity, int bakedStaticBoxShapesStartCapacity, int bakedStaticTriangleShapesStartCapacity, int bakedStaticCapsuleShapesStartCapacity, int bakedStaticHullShapesStartCapacity, int bakedStaticHullDataStartCapacity, int bakedStaticBodiesStartCapacity, int runtimeStaticTreeStartCapacity, int runtimeStaticPlayerShapesStartCapacity, int runtimeStaticSphereShapesStartCapacity, int runtimeStaticBoxShapesStartCapacity, int runtimeStaticRoundedBoxShapesStartCapacity, int runtimeStaticTriangleShapesStartCapacity, int runtimeStaticCapsuleShapesStartCapacity, int runtimeStaticHullShapesStartCapacity, int runtimeStaticHullDataStartCapacity, int runtimeStaticTerrainShapesStartCapacity, int runtimeStaticCompoundShapesStartCapacity, int runtimeStaticShapesLocalTransformIdsStartCapacity, int runtimeStaticShapesCompoundItemsStartCapacity, int runtimeStaticBodiesStartCapacity, int runtimeDynamicRegularGridItemsStartCapacity, int runtimeDynamicRegularGridLinksStartCapacity, int runtimeDynamicPlayerShapesStartCapacity, int runtimeDynamicSphereShapesStartCapacity, int runtimeDynamicBoxShapesStartCapacity, int runtimeDynamicRoundedBoxShapesStartCapacity, int runtimeDynamicTriangleShapesStartCapacity, int runtimeDynamicCapsuleShapesStartCapacity, int runtimeDynamicHullShapesStartCapacity, int runtimeDynamicHullDataStartCapacity, int runtimeDynamicTerrainShapesStartCapacity, int runtimeDynamicCompoundShapesStartCapacity, int runtimeDynamicShapesLocalTransformIdsStartCapacity, int runtimeDynamicShapesCompoundItemsStartCapacity, int runtimeDynamicBodiesStartCapacity, IPhysicsRules rules)
		{
		}
	}
}
