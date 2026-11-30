using Models.Utils.Serialization.Settings;

namespace Models.Physics.Serialization.Settings
{
	public struct PhysicsShapeLinkedListDataAsyncSettings
	{
		public ArrayAsyncSerializerSettings Nodes;

		public ArrayAsyncSerializerSettings LocalTransformIds;

		public ArrayAsyncSerializerSettings Links;
	}
}
