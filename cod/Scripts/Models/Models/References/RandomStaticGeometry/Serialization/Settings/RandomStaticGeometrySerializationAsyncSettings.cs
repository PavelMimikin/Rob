using Models.References.Colliders.Serialization.Settings;
using Models.Utils.Serialization.Settings;

namespace Models.References.RandomStaticGeometry.Serialization.Settings
{
	public struct RandomStaticGeometrySerializationAsyncSettings
	{
		public AsyncItemsArrayAsyncSerializerSettings Groups;

		public AsyncItemsArrayAsyncSerializerSettings Items;

		public CollidersDescriptionAsyncSettings Colliders;
	}
}
