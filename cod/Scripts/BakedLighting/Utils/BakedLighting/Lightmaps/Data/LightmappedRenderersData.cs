using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.BakedLighting.Lightmaps.Data
{
	[Serializable]
	public class LightmappedRenderersData
	{
		public List<MeshRenderer> Renderers;

		public List<int> LightmapIndex;

		public List<Vector4> LightmapScaleOffset;

		public List<Texture2D> LightmapsColor;

		public List<Texture2D> LightmapsDirection;

		public List<Texture2D> LightmapsShadow;

		public LightmappedRenderersData(List<MeshRenderer> renderers, List<int> lightmapIndex, List<Vector4> lightmapScaleOffset, List<Texture2D> lightmapsColor, List<Texture2D> lightmapsDirection, List<Texture2D> lightmapsShadow)
		{
		}

		public void Apply()
		{
		}

		private static bool IsSameTextures(Texture2D first, Texture2D second)
		{
			return false;
		}

		private static bool IsNullLightMap(LightmapData lightmapData)
		{
			return false;
		}
	}
}
