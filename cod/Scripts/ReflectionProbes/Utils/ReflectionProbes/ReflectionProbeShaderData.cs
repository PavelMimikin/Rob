using System;
using UnityEngine;

namespace Utils.ReflectionProbes
{
	[Serializable]
	public struct ReflectionProbeShaderData
	{
		public Texture Cubemap;

		public Vector4 PositionWS;

		public Vector4 Rotation;

		public Vector4 BoxMin;

		public Vector4 BoxMax;

		public static ReflectionProbeShaderData CreateWithEmptyTexture()
		{
			return default(ReflectionProbeShaderData);
		}

		public static ReflectionProbeShaderData From(ReflectionProbe reflectionProbe)
		{
			return default(ReflectionProbeShaderData);
		}

		public static ReflectionProbeShaderData From(Cubemap cubemap, float intensity)
		{
			return default(ReflectionProbeShaderData);
		}

		public static Texture2D GetEmptyCubemap()
		{
			return null;
		}
	}
}
