using System;
using UnityEngine;

namespace Utils.Grass.Scripts.Data
{
	[Serializable]
	public class GrassQualityPreset
	{
		public bool Render;

		public float DistanceForLodCalculations;

		[Range(0f, 3f)]
		public int MaxLod;

		[Range(0f, 2f)]
		public float LodBias;

		public bool EnableWind;

		public bool EnableSimpleLighting;

		public bool EnableLodCrossFade;

		public bool GrassEffectsEnabled;
	}
}
