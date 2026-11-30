using System;
using UnityEngine;

namespace Utils.BakedLighting.Lightmaps.Data
{
	[Serializable]
	public class MixedLightBakingOutput
	{
		public int ProbeOcclusionLightIndex;

		public int OcclusionMaskChannel;

		public LightmapBakeType LightmapBakeType;

		public MixedLightingMode MixedLightingMode;

		public bool IsBaked;

		public MixedLightBakingOutput(LightBakingOutput lightBakingOutput)
		{
		}

		public LightBakingOutput ToLightBakingOutput()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(LightBakingOutput);
		}
	}
}
