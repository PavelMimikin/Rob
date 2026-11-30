using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct TexturePaintParametricTransformPayloadDataPack
	{
		[Key(0)]
		public Matrix4x4DataPack contentToWorld;

		[Key(1)]
		public Vector2[] quadCorners;

		[Key(2)]
		public string channel;

		public void CopyFrom(TexturePaintLayer layer)
		{
		}

		public void ApplyTo(TexturePaintLayer layer)
		{
		}
	}
}
