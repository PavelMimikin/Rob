using System;
using ColorTheme;
using UnityEngine;

namespace Game.Global.Inventory.Reveal.Views
{
	[Serializable]
	public struct IconRevealFxSettings
	{
		public PaletteColor RevealColor;

		public PaletteColor GlowColor;

		[Range(0f, 10f)]
		public float GlowIntensity;

		[Range(0.05f, 8f)]
		public float GlowPower;

		[Min(0f)]
		public float Duration;

		public AnimationCurve ProgressCurve;
	}
}
