using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.Universal
{
	internal static class Light2DManager
	{
		private static SortingLayer[] s_SortingLayers;

		[CompilerGenerated]
		private static readonly List<Light2D> _003Clights_003Ek__BackingField;

		public static List<Light2D> lights
		{
			[CompilerGenerated]
			get
			{
				return _003Clights_003Ek__BackingField;
			}
		}

		internal static void Initialize()
		{
		}

		internal static void Dispose()
		{
		}

		public static void RegisterLight(Light2D light)
		{
		}

		public static void DeregisterLight(Light2D light)
		{
		}

		public static void ErrorIfDuplicateGlobalLight(Light2D light)
		{
		}

		public static bool GetGlobalColor(int sortingLayerIndex, int blendStyleIndex, out Color color)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			color = default(Color);
			return false;
		}

		private static bool ContainsDuplicateGlobalLight(int sortingLayerIndex, int blendStyleIndex)
		{
			return false;
		}

		public static SortingLayer[] GetCachedSortingLayer()
		{
			return null;
		}
	}
}
