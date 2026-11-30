using Models.Utils.Serialization.Settings;

namespace Models.Physics.Serialization.Settings
{
	public struct PhysicsDataSerializationAsyncSettings
	{
		public PhysicsStaticShapesDataAsyncSettings StaticShapes;

		public PhysicsLinkedListDataAsyncSettings StaticBodies;

		public PhysicsShapesDataAsyncSettings Shapes;

		public PhysicsLinkedListDataAsyncSettings RigidBodies;

		public PhysicsLinkedListDataAsyncSettings ConstraintPointers;

		public PhysicsConstraintsDataAsyncSettings Constraints;

		public ArrayAsyncSerializerSettings BVHTree;

		public PhysicsRegularGridDataAsyncSettings RegularGrid;

		public PhysicsLinkedListDataAsyncSettings BodyIdLinkedList;
	}
}
