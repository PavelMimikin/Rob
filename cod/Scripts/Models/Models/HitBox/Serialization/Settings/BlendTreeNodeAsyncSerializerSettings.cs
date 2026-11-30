using Models.Utils.Serialization.Settings;

namespace Models.HitBox.Serialization.Settings
{
	public struct BlendTreeNodeAsyncSerializerSettings
	{
		public AsyncItemsArrayAsyncSerializerSettings Nodes;

		public ArrayAsyncSerializerSettings FloatArray;

		public ArrayAsyncSerializerSettings ReferenceArray;
	}
}
