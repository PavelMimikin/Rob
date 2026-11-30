using System;
using ColorTheme;
using UnityEngine;

namespace Game.Global.Inventory.Reveal.Views
{
	[Serializable]
	public struct RevealShineFxSettings
	{
		public enum BlendMode
		{
			AlphaBlend = 0,
			Additive = 1
		}

		public Sprite ShineSprite;

		public BlendMode Blend;

		public PaletteColor Color;

		public float Angle;

		[Range(0.001f, 2f)]
		public float Width;

		[Range(0.001f, 1f)]
		public float Softness;

		[Range(0f, 5f)]
		public float Intensity;

		[Min(0f)]
		public float Duration;

		public AnimationCurve ProgressCurve;
	}
}
