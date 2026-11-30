namespace UnityEngine.Rendering.Universal
{
	internal struct LightStats
	{
		public int totalLights;

		public int totalShadowLights;

		public int totalShadows;

		public int totalNormalMapUsage;

		public int totalVolumetricUsage;

		public int totalVolumetricShadowUsage;

		public uint blendStylesUsed;

		public uint blendStylesWithLights;

		public bool useLights
		{
			get
			{
				return false;
			}
		}

		public bool useShadows
		{
			get
			{
				return false;
			}
		}

		public bool useVolumetricLights
		{
			get
			{
				return false;
			}
		}

		public bool useVolumetricShadowLights
		{
			get
			{
				return false;
			}
		}

		public bool useNormalMap
		{
			get
			{
				return false;
			}
		}
	}
}
