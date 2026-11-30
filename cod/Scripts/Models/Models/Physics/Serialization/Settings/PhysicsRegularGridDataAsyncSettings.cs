using Models.Utils.Serialization.Settings;

namespace Models.Physics.Serialization.Settings
{
	public struct PhysicsRegularGridDataAsyncSettings
	{
		public ArrayAsyncSerializerSettings Nodes;

		public PhysicsLinkedListDataAsyncSettings Items;

		public PhysicsLinkedListDataAsyncSettings Links;
	}
}
