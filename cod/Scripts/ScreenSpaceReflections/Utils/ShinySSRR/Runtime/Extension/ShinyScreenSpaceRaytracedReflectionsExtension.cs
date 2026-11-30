using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Utils.ShinySSRR.Runtime.Extension
{
	[Serializable]
	public class ShinyScreenSpaceRaytracedReflectionsExtension
	{
		private static readonly int DoubleRenderersDistanceComparisonOffset;

		[Tooltip("Offset that allows to select double renderers reflections over real reflection.")]
		public FloatParameter DoubleRenderersDistanceComparisonOffsetParam;

		public void SetGlobalSettings()
		{
		}
	}
}
