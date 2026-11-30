using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV1
{
	[MessagePackObject(false)]
	public struct TexturePaintShapePayloadDataPack
	{
		[Key(0)]
		public int shapeKind;

		[Key(1)]
		public Vector2 shapeAnchor;

		[Key(2)]
		public Vector2 shapeCurrent;

		[Key(3)]
		public float shapeStrokeWidth;

		[Key(4)]
		public Vector4 shapeStrokeColor;

		[Key(5)]
		public Vector4 shapeFillColor;

		[Key(6)]
		public int shapeStrokeStyle;

		[Key(7)]
		public float shapeCornerRadius;

		[Key(8)]
		public int shapeLineCap;

		public void CopyFrom(TexturePaintLayer layer)
		{
		}

		public void ApplyTo(TexturePaintLayer layer)
		{
		}
	}
}
