using System;
using System.Collections.Generic;
using System.Numerics;
using Models.References.Character;
using Models.References.Damage;

namespace Models.References.Grenade
{
	public static class GrenadeSettings
	{
		public const int GrenadesMaxCount = 40;

		public const float StartForwardVelocity = 22f;

		public const float StartVerticalVelocity = 6f;

		public const float Gravity = 13f;

		public const float AirResistance = 2f;

		public const float VerticalReflectionPercent = 0.2f;

		public const float HorizontalReflectionPercent = 0.5f;

		public const float DynamicVerticalReflectionVelocity = 4f;

		public const float DynamicHorizontalReflectionVelocity = 8f;

		public const int MaxReflectionsCount = 2;

		public const int MaxPostNormalReflectionsCount = 2;

		public const long RemoveDelayTime = 3000L;

		public const int MaxHeavyEffectsCountPerTick = 10;

		public const int ExpectedHeavyEffectsCountPerGrenade = 3;

		public const int BlindEffectDuration = 3500;

		private const int GrenadeFlyBodyTypeExcludeFilter = 1024;

		public static readonly Func<int, bool> GrenadeFlyBodyTypeFilter;

		public static readonly Quaternion[] DynamicReflectionsMods;

		public static readonly CharacterSpeed CharacterSpeedWithGrenadeInHand;

		public static readonly CharacterSpeed CharacterSpeedOnGrenadeThrowOrHold;

		private static readonly Dictionary<DamageTypeDescription, long> _damageImmuneDurations;

		public static long GetDamageImmuneDuration(DamageTypeDescription damageType)
		{
			return 0L;
		}
	}
}
