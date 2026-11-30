using System;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.Data
{
	[Serializable]
	public class Wave
	{
		[Range(0.001f, 1f)]
		public float Steepness;

		[Range(0.1f, 100f)]
		public float Wavelength;

		[Range(0f, 359f)]
		public float Direction;

		public Wave(float steepness, float waveLength, float direction)
		{
		}
	}
}
