using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.ParticleEffect
{
	public class ParticleEffectAnimationView : MonoBehaviour
	{
		[Serializable]
		private struct ParticleSettings
		{
			[Header("Влияние направления ветра на Velocity")]
			public bool AffectVelocityDirection;

			[Header("Velocity speedModifier умноженный на силу ветра")]
			public bool AffectSpeedModifier;

			public Vector2 MinMaxWindSpeedCoeff;

			[Header("Минимальная и максимальная высота частиц")]
			public bool AffectMultiplierHeight;

			public Vector2 MinMaxVelocityMultiplierHeight;

			[Header("Минимум и максимум Emission Burst[0]")]
			public bool AffectEmissionBurst;

			public Vector2 MinMaxBurst;

			[Header("Минимум и максимум Emission Rate")]
			public bool AffectEmissionRate;

			public Vector2 MinMaxEmissionRate;

			[Header("Минимальный и максимальный флипбук FPS")]
			public bool AffectFlipbookSpeed;

			public Vector2 MinMaxFlipbookSpeed;

			[Header("Минимальный и максимальный размер частицы")]
			public bool AffectSizeMultiplier;

			public Vector2 MinMaxSizeMultiplier;

			[Header("При какой сонаправленности работает эффект (от MinCodirection до 1), иначе работают минимальные значения")]
			public bool AffectCheckCodirection;

			public Transform ParticleTransform;

			public bool AbsoluteCodirection;

			[Range(-1f, 1f)]
			public float MinCodirection;

			[Header("С какой силы ветра начинают работать минимальные значения эффекта")]
			public bool AffectMinStrengthToActivation;

			[Range(0f, 1f)]
			public float StrengthForActivation;

			[Header("Добавляет рандомное число в параметр Time модуля Emission")]
			public bool AffectEmissionTime;
		}

		[SerializeField]
		private List<ParticleSystem> _particleSystems;

		[SerializeField]
		private List<ParticleSettings> _particleSystemsSettings;

		private void Awake()
		{
		}

		public void UpdateParticleSystem()
		{
		}

		public void HideParticleSystem()
		{
		}

		public void ResetParticleSystem()
		{
		}
	}
}
