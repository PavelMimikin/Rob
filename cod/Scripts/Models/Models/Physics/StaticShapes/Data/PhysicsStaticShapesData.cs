using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data.Hull;

namespace Models.Physics.StaticShapes.Data
{
	public class PhysicsStaticShapesData
	{
		public PhysicsLinkedListData<StaticBoxShapeData> Boxes;

		public PhysicsLinkedListData<StaticTriangleShapeData> Triangles;

		public PhysicsLinkedListData<StaticCapsuleShapeData> Capsules;

		public PhysicsLinkedListData<StaticHullShapeData> Hulls;

		public PhysicsLinkedListData<HullShapeData> HullData;
	}
}
