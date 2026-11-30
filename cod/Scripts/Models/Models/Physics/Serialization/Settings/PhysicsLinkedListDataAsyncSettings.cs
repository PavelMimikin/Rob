using Models.Utils.Serialization.Settings;

namespace Models.Physics.Serialization.Settings
{
	public struct PhysicsLinkedListDataAsyncSettings
	{
		public ArrayAsyncSerializerSettings Nodes;

		public ArrayAsyncSerializerSettings Links;
	}
}
