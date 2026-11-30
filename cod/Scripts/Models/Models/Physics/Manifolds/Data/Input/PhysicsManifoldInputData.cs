using Models.Physics.Manifolds.Data.TestsInput;

namespace Models.Physics.Manifolds.Data.Input
{
	public class PhysicsManifoldInputData
	{
		public readonly PhysicsManifoldTestsInputData<BoxBoxManifoldTestInput> BoxBox;

		public readonly PhysicsManifoldTestsInputData<BoxCapsuleManifoldTestInput> BoxCapsule;

		public readonly PhysicsManifoldTestsInputData<BoxTerrainManifoldTestInput> BoxTerrain;

		public readonly PhysicsManifoldTestsInputData<BoxTriangleManifoldTestInput> BoxTriangle;

		public readonly PhysicsManifoldTestsInputData<CapsuleCapsuleManifoldTestInput> CapsuleCapsule;

		public readonly PhysicsManifoldTestsInputData<CapsuleHullManifoldTestInput> CapsuleHull;

		public readonly PhysicsManifoldTestsInputData<HullBoxManifoldTestInput> HullBox;

		public readonly PhysicsManifoldTestsInputData<HullHullManifoldTestInput> HullHull;

		public readonly PhysicsManifoldTestsInputData<HullTerrainManifoldTestInput> HullTerrain;

		public readonly PhysicsManifoldTestsInputData<HullTriangleManifoldTestInput> HullTriangle;

		public readonly PhysicsManifoldTestsInputData<PlayerBoxManifoldTestInput> PlayerBox;

		public readonly PhysicsManifoldTestsInputData<PlayerHullManifoldTestInput> PlayerHull;

		public readonly PhysicsManifoldTestsInputData<PlayerPlayerManifoldTestInput> PlayerPlayer;

		public readonly PhysicsManifoldTestsInputData<PlayerTerrainManifoldTestInput> PlayerTerrain;

		public readonly PhysicsManifoldTestsInputData<PlayerTriangleManifoldTestInput> PlayerTriangle;

		public readonly PhysicsManifoldTestsInputData<RoundedBoxBoxManifoldTestInput> RoundedBoxBox;

		public readonly PhysicsManifoldTestsInputData<RoundedBoxCapsuleManifoldTestInput> RoundedBoxCapsule;

		public readonly PhysicsManifoldTestsInputData<RoundedBoxHullManifoldTestInput> RoundedBoxHull;

		public readonly PhysicsManifoldTestsInputData<RoundedBoxTerrainManifoldTestInput> RoundedBoxTerrain;

		public readonly PhysicsManifoldTestsInputData<RoundedBoxTriangleManifoldTestInput> RoundedBoxTriangle;

		public readonly PhysicsManifoldTestsInputData<SphereHullManifoldTestInput> SphereHull;

		public readonly PhysicsManifoldTestsInputData<SphereSphereManifoldTestInput> SphereSphere;

		public readonly PhysicsManifoldTestsInputData<SphereTriangleManifoldTestInput> SphereTriangle;
	}
}
