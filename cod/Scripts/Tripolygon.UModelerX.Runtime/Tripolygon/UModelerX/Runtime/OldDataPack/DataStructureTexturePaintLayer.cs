using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureTexturePaintLayer
	{
		public enum Type
		{
			Paint = 0,
			Fill = 1,
			Group = 2,
			Sticker = 3,
			[Obsolete("대신 Sticker 사용")]
			Decal = 3,
			[Obsolete("대신 Paint 사용")]
			Normal = 0
		}

		public int id;

		public Type type;

		public BlendType blendType;

		public string name;

		public int opacity;

		public bool visible;

		public int group;

		public List<DataStructureTexturePaintProperty> texturePaintProperty;

		public Vector2 tiling;

		public Vector2 offset;

		public Vector3 decalNormal;

		public Vector3 decalSize;

		public float decalrotation;

		public Vector3 decalPosition;

		public Vector3 cameraPosition;

		public float decalSizeAspectRatio;

		public bool isMaskSelected;

		public Vector2[] wrapOffset;

		public List<DataStructureTexturePaintBitmap> bitmap;

		public float rotation;

		internal void Deserialize(TexturePaintLayer texturePaintLayer)
		{
		}
	}
}
