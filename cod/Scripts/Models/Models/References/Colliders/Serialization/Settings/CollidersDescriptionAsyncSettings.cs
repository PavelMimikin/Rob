using Models.Utils.Serialization.Settings;

namespace Models.References.Colliders.Serialization.Settings
{
	public struct CollidersDescriptionAsyncSettings
	{
		public ArrayAsyncSerializerSettings Boxes;

		public ArrayAsyncSerializerSettings Triangles;

		public ArrayAsyncSerializerSettings Capsules;

		public ArrayAsyncSerializerSettings Hulls;

		public ArrayAsyncSerializerSettings HullData;
	}
}
