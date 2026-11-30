using System;

namespace Utils.Builder.Content.Water.Scripts.Data
{
	[Serializable]
	public struct WaterQualityPreset : IEquatable<WaterQualityPreset>
	{
		public int MaxQuadTreeDeepness;

		public bool UseMaterialWithoutVertexMovement;

		public WaterShaderQuality WaterShaderQuality;

		public static bool operator ==(WaterQualityPreset item0, WaterQualityPreset item1)
		{
			return false;
		}

		public static bool operator !=(WaterQualityPreset item0, WaterQualityPreset item1)
		{
			return false;
		}

		public bool Equals(WaterQualityPreset other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
