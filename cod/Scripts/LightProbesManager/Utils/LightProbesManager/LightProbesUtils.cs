using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.LightProbesManager
{
	public static class LightProbesUtils
	{
		private static readonly Vector4[] _ambientArray;

		private static readonly int _ambientSHA;

		public static readonly int ForceAmbientProbeWhenNotInPlaymode;

		public static readonly int LightAndOcclusionProbesGraphicsBuffer;

		public const int NoCurrentTetrahedron = -1;

		public static LightProbeData GetLightProbeData(SphericalHarmonicsL2 lightProbe)
		{
			return default(LightProbeData);
		}

		public static LightAndOcclusionProbeData Interpolate(Vector4 interpolationWeights, LightAndOcclusionProbeData probe0, LightAndOcclusionProbeData probe1, LightAndOcclusionProbeData probe2, LightAndOcclusionProbeData probe3)
		{
			return default(LightAndOcclusionProbeData);
		}

		public static LightAndOcclusionProbeData Lerp(LightAndOcclusionProbeData a, LightAndOcclusionProbeData b, float t)
		{
			return default(LightAndOcclusionProbeData);
		}

		private static LightProbeData Interpolate(Vector4 interpolationWeights, LightProbeData probe0, LightProbeData probe1, LightProbeData probe2, LightProbeData probe3)
		{
			return default(LightProbeData);
		}

		private static LightProbeData Lerp(LightProbeData a, LightProbeData b, float t)
		{
			return default(LightProbeData);
		}

		public static void SetAmbientProbeGlobalUniforms(LightProbeData ambientProbeData)
		{
		}

		public static void SetAmbientProbeGlobalUniforms(SphericalHarmonicsL2 ambientProbe)
		{
		}
	}
}
