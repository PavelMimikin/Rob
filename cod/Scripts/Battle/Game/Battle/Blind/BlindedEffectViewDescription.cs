using System;
using Core;
using Framework.Core.Identified;
using Models.References.Grenade.BlindedEffect;
using UnityEngine;

namespace Game.Battle.Blind
{
	[Serializable]
	public class BlindedEffectViewDescription : IIdentified
	{
		[HideInInspector]
		[SerializeField]
		private string _id;

		[SerializeField]
		public Texture2D ExplosionMask;

		[SerializeField]
		public float ExplosionMaskStrength;

		[SerializeField]
		public float HardLightColorStrength;

		[SerializeField]
		public float BurnColorStrength;

		[SerializeField]
		public float BlurStrength;

		[SerializeField]
		public Color FullBlindedColor;

		[SerializeField]
		public Color BurnColor;

		[SerializeField]
		public AnimationCurve BlindedOpacity;

		[SerializeField]
		public AnimationCurve ExplosionSize;

		[SerializeField]
		public AnimationCurve BackMaskOpacity;

		[SerializeField]
		public AnimationCurve BlindedSeveralTimesOpacity;

		[SerializeField]
		public bool UseChromaticAberration;

		[SerializeField]
		public float ChromaticAberrationStrength;

		[SerializeField]
		public float ChromaticAberrationRotationSpeed;

		[field: SerializeField]
		public IdentifiedProperty<BlindedEffectDescription> Identified { get; private set; }

		public string Id
		{
			get
			{
				return null;
			}
		}
	}
}
