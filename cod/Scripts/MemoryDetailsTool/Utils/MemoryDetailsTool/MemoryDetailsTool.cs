using System.Collections.Generic;
using UnityEngine;

namespace Utils.MemoryDetailsTool
{
	public static class MemoryDetailsTool
	{
		public static MemoryReport GetMemoryReport(GameObject obj, HashSet<Renderer> excludedRenderers = null)
		{
			return null;
		}

		private static void AnalyzeComponents(MemoryReport memoryReport, Transform[] allTransforms)
		{
		}

		private static void AnalyzeMeshes(MemoryReport memoryReport, GameObject obj, HashSet<Renderer> excludedRenderers)
		{
		}

		private static void AnalyzeMaterialsAndTextures(MemoryReport memoryReport, GameObject obj, HashSet<Renderer> excludedRenderers)
		{
		}

		private static void CollectTexturesFromMaterial(MemoryReport memoryReport, Material material)
		{
		}

		private static void AddTextureToCollection(MemoryReport memoryReport, Texture texture)
		{
		}

		public static LODGroup[] CollectLODGroups(GameObject obj, Dictionary<int, bool> levels)
		{
			return null;
		}

		public static void CalculateExcludedLodRenderers(LODGroup[] lodGroups, Dictionary<int, bool> lodLevels, HashSet<Renderer> excludedRenderers)
		{
		}
	}
}
