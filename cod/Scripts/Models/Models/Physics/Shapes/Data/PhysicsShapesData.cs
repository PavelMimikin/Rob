using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data.Compound;
using Models.Physics.Shapes.Data.Hull;

namespace Models.Physics.Shapes.Data
{
	public class PhysicsShapesData
	{
		public PhysicsShapeLinkedListData<PlayerShapeData> Players;

		public PhysicsShapeLinkedListData<SphereShapeData> Spheres;

		public PhysicsShapeLinkedListData<BoxShapeData> Boxes;

		public PhysicsShapeLinkedListData<RoundedBoxShapeData> RoundedBoxes;

		public PhysicsLinkedListData<TriangleShapeData> Triangles;

		public PhysicsShapeLinkedListData<CapsuleShapeData> Capsules;

		public PhysicsShapeLinkedListData<RuntimeHullShapeData> Hulls;

		public PhysicsLinkedListData<TerrainShapeData> Terrains;

		public PhysicsLinkedListData<CompoundShapeData> Compounds;

		public PhysicsLinkedListData<HullShapeData> HullData;

		public PhysicsLinkedListData<PhysicsShapeLocalTransformData> LocalTransforms;

		public PhysicsLinkedListData<PhysicsShapeCompoundItemData> CompoundItems;
	}
}
