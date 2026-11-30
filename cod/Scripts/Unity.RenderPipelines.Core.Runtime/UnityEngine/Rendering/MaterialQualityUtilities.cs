using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering
{
	[MovedFrom("Utilities")]
	public static class MaterialQualityUtilities
	{
		public static string[] KeywordNames;

		public static string[] EnumNames;

		public static ShaderKeyword[] Keywords;

		public static MaterialQuality GetHighestQuality(this MaterialQuality levels)
		{
			return (MaterialQuality)0;
		}

		public static MaterialQuality GetClosestQuality(this MaterialQuality availableLevels, MaterialQuality requestedLevel)
		{
			return (MaterialQuality)0;
		}

		public static void SetGlobalShaderKeywords(this MaterialQuality level)
		{
		}

		public static void SetGlobalShaderKeywords(this MaterialQuality level, CommandBuffer cmd)
		{
		}

		public static int ToFirstIndex(this MaterialQuality level)
		{
			return 0;
		}

		public static MaterialQuality FromIndex(int index)
		{
			return (MaterialQuality)0;
		}
	}
}
