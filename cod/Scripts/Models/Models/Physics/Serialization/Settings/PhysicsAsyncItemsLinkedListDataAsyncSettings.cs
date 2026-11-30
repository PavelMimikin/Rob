using Models.Utils.Serialization.Settings;

namespace Models.Physics.Serialization.Settings
{
	public struct PhysicsAsyncItemsLinkedListDataAsyncSettings
	{
		public AsyncItemsArrayAsyncSerializerSettings Nodes;

		public ArrayAsyncSerializerSettings Links;
	}
}
