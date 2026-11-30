using Models.HitBox.Serialization.Settings;
using Models.Physics.Serialization.Settings;
using Models.References.RandomStaticGeometry.Serialization.Settings;
using Models.Utils.Serialization.Settings;

namespace Models.References.Content
{
	public static class ContentSerializationDescription
	{
		private static readonly ArrayAsyncSerializerSettings _intArrayAsyncSettings;

		private static readonly ArrayAsyncSerializerSettings _floatArrayAsyncSettings;

		private static readonly ArrayAsyncSerializerSettings _byteArrayAsyncSettings;

		private static readonly ArrayAsyncSerializerSettings _hullAsyncSettings;

		private static readonly ArrayAsyncSerializerSettings _referenceAsyncSettings;

		public static readonly PhysicsDataSerializationAsyncSettings StaticGeometrySerializationAsyncSettings;

		public static readonly RandomStaticGeometrySerializationAsyncSettings RandomStaticGeometrySerializationAsyncSettings;

		public static readonly BlendTreeNodeAsyncSerializerSettings AnimationsSerializationAsyncSettings;
	}
}
