using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.BakedLighting.Lightmaps.Data
{
	[Serializable]
	public class MixedLightsData
	{
		public List<Light> Lights;

		public List<MixedLightBakingOutput> LightBakingOutputs;

		public MixedLightsData(List<Light> lights, List<MixedLightBakingOutput> lightBakingOutputs)
		{
		}

		public void Apply()
		{
		}
	}
}
