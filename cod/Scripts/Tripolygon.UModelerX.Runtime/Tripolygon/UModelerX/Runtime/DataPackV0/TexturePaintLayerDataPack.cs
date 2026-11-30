using System;
using Tripolygon.UModelerX.Runtime.MessagePack;

namespace Tripolygon.UModelerX.Runtime.DataPackV0
{
	[MessagePackObject(false)]
	public struct TexturePaintLayerDataPack : UMXDataPackSerializer<TexturePaintLayer>
	{
		public enum Type
		{
			Paint = 0,
			Fill = 1,
			Group = 2,
			Sticker = 3,
			Text = 4,
			Shape = 5,
			[Obsolete("대신 Sticker 사용")]
			Decal = 3,
			[Obsolete("대신 Paint 사용")]
			Normal = 0
		}

		[Key(0)]
		public int id;

		[Key(1)]
		public Type type;

		[Key(2)]
		public BlendType blendType;

		[Key(3)]
		public string name;

		[Key(4)]
		public int opacity;

		[Key(5)]
		public bool visible;

		[Key(6)]
		public int group;

		[Key(7)]
		public TexturePaintPropertyDataPack[] texturePaintProperty;

		[Key(8)]
		public Vector2 tiling;

		[Key(9)]
		public Vector2 offset;

		[Key(10)]
		public Vector3 decalNormal;

		[Key(11)]
		public Vector3 decalSize;

		[Key(12)]
		public float decalrotation;

		[Key(13)]
		public Vector3 decalPosition;

		[Key(14)]
		public Vector3 cameraPosition;

		[Key(15)]
		public float decalSizeAspectRatio;

		[Key(16)]
		public bool isMaskSelected;

		[Key(17)]
		public Vector2[] wrapOffset;

		[Key(18)]
		public TexturePaintBitmapDataPack[] bitmap;

		[Key(19)]
		public float rotation;

		[Key(20)]
		public TexturePaintTextPayloadDataPack textPayload;

		[Key(21)]
		public TexturePaintShapePayloadDataPack shapePayload;

		[Key(22)]
		public TexturePaintParametricTransformPayloadDataPack parametricPayload;

		void UMXDataPackSerializer<TexturePaintLayer>.Serialize(TexturePaintLayer texturePaintLayer)
		{
		}

		void UMXDataPackSerializer<TexturePaintLayer>.Deserialize(out TexturePaintLayer texturePaintLayer)
		{
			texturePaintLayer = null;
		}
	}
}
