using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils.Builder.Content.Water.Scripts.Data
{
	[Serializable]
	[CreateAssetMenu(fileName = "WaterSettings", menuName = "ScriptableObjects/Water/Settings", order = 0)]
	public class WaterSettings : ScriptableObject
	{
		public Gradient AbsorptionRamp;

		public Gradient AbsorptionRampObjects;

		public Gradient AbsorptionRampWhereGeometryNotVisible;

		public Gradient ScatterRamp;

		public Texture2D FoamRamp;

		public Gradient DeepWaterRamp;

		public List<Wave> Waves;

		public int RandomSeed;

		public BasicWaves BasicWaveSettings;

		public FoamSettings FoamSettings;

		public bool Init;
	}
}
