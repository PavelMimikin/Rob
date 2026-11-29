using Models.Physics.Rules;
using Models.Physics.Types;

namespace Models.References.Physics;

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

	public ShapeType PlayerShapeType { get; }

	public float PlayerMinLinearVelocitySqr { get; }

	public float PlayerMinAngularVelocitySqr { get; }

	public float ActivityThreshold { get; }

	public float ManifoldMargin { get; }

	public int NarrowPhaseMaxContactPointsForSingleManifoldQuery { get; }

	public float SolverMinRestitutionVelocity { get; }

	public float SolverAllowedPenetration { get; }

	public float SolverStopConditionCorrectiveImpulse { get; }

	public float SolverDefaultBaumgarteStabilizationErrorCorrection { get; }

	public float SolverPlayersBaumgarteStabilizationErrorCorrection { get; }

	public int SolverIterationsCount { get; }

	public float RegularGridNodeSize { get; }

	public int BakedStaticTreeStartCapacity { get; }

	public int BakedStaticBoxShapesStartCapacity { get; }

	public int BakedStaticTriangleShapesStartCapacity { get; }

	public int BakedStaticCapsuleShapesStartCapacity { get; }

	public int BakedStaticHullShapesStartCapacity { get; }

	public int BakedStaticHullDataStartCapacity { get; }

	public int BakedStaticBodiesStartCapacity { get; }

	public int RuntimeStaticTreeStartCapacity { get; }

	public int RuntimeStaticPlayerShapesStartCapacity { get; }

	public int RuntimeStaticSphereShapesStartCapacity { get; }

	public int RuntimeStaticBoxShapesStartCapacity { get; }

	public int RuntimeStaticRoundedBoxShapesStartCapacity { get; }

	public int RuntimeStaticTriangleShapesStartCapacity { get; }

	public int RuntimeStaticCapsuleShapesStartCapacity { get; }

	public int RuntimeStaticHullShapesStartCapacity { get; }

	public int RuntimeStaticHullDataStartCapacity { get; }

	public int RuntimeStaticTerrainShapesStartCapacity { get; }

	public int RuntimeStaticCompoundShapesStartCapacity { get; }

	public int RuntimeStaticShapesLocalTransformIdsStartCapacity { get; }

	public int RuntimeStaticShapesCompoundItemsStartCapacity { get; }

	public int RuntimeStaticBodiesStartCapacity { get; }

	public int RuntimeDynamicRegularGridItemsStartCapacity { get; }

	public int RuntimeDynamicRegularGridLinksStartCapacity { get; }

	public int RuntimeDynamicPlayerShapesStartCapacity { get; }

	public int RuntimeDynamicSphereShapesStartCapacity { get; }

	public int RuntimeDynamicBoxShapesStartCapacity { get; }

	public int RuntimeDynamicRoundedBoxShapesStartCapacity { get; }

	public int RuntimeDynamicTriangleShapesStartCapacity { get; }

	public int RuntimeDynamicCapsuleShapesStartCapacity { get; }

	public int RuntimeDynamicHullShapesStartCapacity { get; }

	public int RuntimeDynamicHullDataStartCapacity { get; }

	public int RuntimeDynamicTerrainShapesStartCapacity { get; }

	public int RuntimeDynamicCompoundShapesStartCapacity { get; }

	public int RuntimeDynamicShapesLocalTransformIdsStartCapacity { get; }

	public int RuntimeDynamicShapesCompoundItemsStartCapacity { get; }

	public int RuntimeDynamicBodiesStartCapacity { get; }

	public int DistanceNormalConstraintsStartCapacity { get; }

	public int LinearVelocityLimitationConstraintsStartCapacity { get; }

	public int StaticContactConstraintsStartCapacity { get; }

	public int BroadPhaseContactsDataStartCapacity { get; }

	public int NarrowPhaseContactsDataStartCapacity { get; }

	public int NarrowPhaseContactCachesStartCapacity { get; }

	public int IslandsStartCapacity { get; }

	public int IslandBodiesStartCapacity { get; }

	public int IslandContactsStartCapacity { get; }

	public IPhysicsRules Rules { get; }

	public static PhysicsSceneSettingsDescription Shooter { get; }

	public static PhysicsSceneSettingsDescription Prison { get; }

	public static PhysicsSceneSettingsDescription Hub { get; }

	public static PhysicsSceneSettingsDescription Debug { get; }

	private PhysicsSceneSettingsDescription(float manifoldMargin, ShapeType playerShapeType, int broadPhaseContactsDataStartCapacity, int islandsStartCapacity, int islandBodiesStartCapacity, int islandContactsStartCapacity, float solverMinRestitutionVelocity, float solverAllowedPenetration, float solverDefaultBaumgarteStabilizationErrorCorrection, float solverPlayersBaumgarteStabilizationErrorCorrection, int solverIterationsCount, float playerMinLinearVelocitySqr, float playerMinAngularVelocitySqr, int linearVelocityLimitationConstraintsStartCapacity, int distanceNormalConstraintsStartCapacity, float solverStopConditionCorrectiveImpulse, int staticContactConstraintsStartCapacity, float regularGridNodeSize, int narrowPhaseContactsDataStartCapacity, int narrowPhaseMaxContactPointsForSingleManifoldQuery, float activityThreshold, int narrowPhaseContactCachesStartCapacity, int bakedStaticTreeStartCapacity, int bakedStaticBoxShapesStartCapacity, int bakedStaticTriangleShapesStartCapacity, int bakedStaticCapsuleShapesStartCapacity, int bakedStaticHullShapesStartCapacity, int bakedStaticHullDataStartCapacity, int bakedStaticBodiesStartCapacity, int runtimeStaticTreeStartCapacity, int runtimeStaticPlayerShapesStartCapacity, int runtimeStaticSphereShapesStartCapacity, int runtimeStaticBoxShapesStartCapacity, int runtimeStaticRoundedBoxShapesStartCapacity, int runtimeStaticTriangleShapesStartCapacity, int runtimeStaticCapsuleShapesStartCapacity, int runtimeStaticHullShapesStartCapacity, int runtimeStaticHullDataStartCapacity, int runtimeStaticTerrainShapesStartCapacity, int runtimeStaticCompoundShapesStartCapacity, int runtimeStaticShapesLocalTransformIdsStartCapacity, int runtimeStaticShapesCompoundItemsStartCapacity, int runtimeStaticBodiesStartCapacity, int runtimeDynamicRegularGridItemsStartCapacity, int runtimeDynamicRegularGridLinksStartCapacity, int runtimeDynamicPlayerShapesStartCapacity, int runtimeDynamicSphereShapesStartCapacity, int runtimeDynamicBoxShapesStartCapacity, int runtimeDynamicRoundedBoxShapesStartCapacity, int runtimeDynamicTriangleShapesStartCapacity, int runtimeDynamicCapsuleShapesStartCapacity, int runtimeDynamicHullShapesStartCapacity, int runtimeDynamicHullDataStartCapacity, int runtimeDynamicTerrainShapesStartCapacity, int runtimeDynamicCompoundShapesStartCapacity, int runtimeDynamicShapesLocalTransformIdsStartCapacity, int runtimeDynamicShapesCompoundItemsStartCapacity, int runtimeDynamicBodiesStartCapacity, IPhysicsRules rules)
	{
	}
}
