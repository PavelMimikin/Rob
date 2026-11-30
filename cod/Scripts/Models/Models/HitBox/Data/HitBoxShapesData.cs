using Models.HitBox.Data.Shapes;
using Models.Physics.Collections.Data;
using Models.Physics.Shapes.Data.Hull;

namespace Models.HitBox.Data
{
	public class HitBoxShapesData
	{
		public PhysicsListData<HitBoxSphereShape> Spheres;

		public PhysicsListData<HitBoxCapsuleShape> Capsules;

		public PhysicsListData<HitBoxBoxShape> Boxes;

		public PhysicsListData<HitBoxHullShape> Hulls;

		public PhysicsLinkedListData<HullShapeData> HullData;

		public HitBoxShapesData Copy()
		{
			return null;
		}
	}
}
