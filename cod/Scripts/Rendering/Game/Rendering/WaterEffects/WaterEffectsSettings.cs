using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.WaterEffects
{
	[Serializable]
	public class WaterEffectsSettings
	{
		public RenderPassEvent PassEvent;

		public int SimulationPixelsPerMeter;

		public float OceanSimulationSize;

		public ComputeShader FeedbackShader;

		public float Dispersion;
	}
}
