using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime.OldDataPack
{
	[Serializable]
	public class DataStructureTexturePaintProperty
	{
		public string channel;

		public bool active;

		public Color color;

		public float value;

		public Texture filltexture;

		internal void Deserialize(TexturePaintProperty texturePaintPorperty)
		{
		}
	}
}
