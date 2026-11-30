using UnityEngine;

namespace Game.Rendering.BlindedEffect
{
	public struct BlindingPropertiesRuntime
	{
		public Texture2D ExplosionMask;

		public float ExplosionMaskStrength;

		public float HardLightColorStrength;

		public float BurnColorStrength;

		public float BlurStrength;

		public Color FullBlindedColor;

		public Color BurnColor;

		public float BlindedOpacity;

		public float ExplosionSize;

		public float BackFrontMask;

		public bool UseChromaticAberration;

		public float ChromaticAberrationStrength;

		public float ChromaticAberrationRotationSpeed;

		public bool IsBlindedSeveralTimes;

		public float BlindedSeveralTimesOpacity;

		public Vector2 FlashGrenadeExplosionNormalizedScreenUv;
	}
}
