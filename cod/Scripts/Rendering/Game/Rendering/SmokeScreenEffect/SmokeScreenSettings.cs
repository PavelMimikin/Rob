using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.SmokeScreenEffect
{
	[Serializable]
	public class SmokeScreenSettings
	{
		public RenderPassEvent PassEvent;

		public Shader SmokeScreenShader;

		public Color SmokeColor;

		[Range(0f, 0.1f)]
		public float SmokeDensity;
	}
}
