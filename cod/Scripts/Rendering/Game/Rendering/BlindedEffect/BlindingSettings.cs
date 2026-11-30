using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.Rendering.BlindedEffect
{
	[Serializable]
	public class BlindingSettings
	{
		[Space]
		[Header("Settings")]
		public RenderPassEvent Pass;

		public Shader BlindingShader;

		public Compression EffectCompression;
	}
}
