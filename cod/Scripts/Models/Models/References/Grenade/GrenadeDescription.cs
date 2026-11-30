using System;
using System.Runtime.CompilerServices;
using Models.References.Damage;
using Models.References.Grenade.GrenadeDamage;
using Models.Utils.EnumItem;
using References.Attributes;

namespace Models.References.Grenade
{
	[BinarySerializable]
	public class GrenadeDescription : MyEnumItem
	{
		[CompilerGenerated]
		private readonly long _003CTriggerTimer_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPeriodsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPeriodDuration_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IGrenadeInstantDamage _003CInstantDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly float _003CSpecialEffectsRadius_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CInstantBlindSpecialEffect_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPeriodSmokeSpecialEffect_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CPeriodDamageSpecialEffect_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<DamageTypeDescription> _003CPeriodDamageTypeSpecialEffectFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsMustSleepOnTrigger_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CIsPeriodDamageSpecialEffect_003Ek__BackingField;

		public long TriggerTimer
		{
			[CompilerGenerated]
			get
			{
				return _003CTriggerTimer_003Ek__BackingField;
			}
		}

		public int PeriodsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodsCount_003Ek__BackingField;
			}
		}

		public int PeriodDuration
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodDuration_003Ek__BackingField;
			}
		}

		public IGrenadeInstantDamage InstantDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CInstantDamage_003Ek__BackingField;
			}
		}

		public float SpecialEffectsRadius
		{
			[CompilerGenerated]
			get
			{
				return _003CSpecialEffectsRadius_003Ek__BackingField;
			}
		}

		public bool InstantBlindSpecialEffect
		{
			[CompilerGenerated]
			get
			{
				return _003CInstantBlindSpecialEffect_003Ek__BackingField;
			}
		}

		public bool IsPeriodSmokeSpecialEffect
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPeriodSmokeSpecialEffect_003Ek__BackingField;
			}
		}

		public int PeriodDamageSpecialEffect
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodDamageSpecialEffect_003Ek__BackingField;
			}
		}

		public Func<DamageTypeDescription> PeriodDamageTypeSpecialEffectFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CPeriodDamageTypeSpecialEffectFunc_003Ek__BackingField;
			}
		}

		public DamageTypeDescription PeriodDamageTypeSpecialEffect
		{
			get
			{
				return null;
			}
		}

		public bool IsMustSleepOnTrigger
		{
			[CompilerGenerated]
			get
			{
				return _003CIsMustSleepOnTrigger_003Ek__BackingField;
			}
		}

		public bool IsPeriodDamageSpecialEffect
		{
			[CompilerGenerated]
			get
			{
				return _003CIsPeriodDamageSpecialEffect_003Ek__BackingField;
			}
		}

		public GrenadeDescription(string id, int index, long triggerTimer, [System.Runtime.CompilerServices.Nullable(2)] IGrenadeInstantDamage instantDamage, float specialEffectsRadius, bool instantBlindSpecialEffect, int periodsCount, int periodDuration, bool isPeriodSmokeSpecialEffect, int periodDamageSpecialEffect, Func<DamageTypeDescription> periodDamageTypeSpecialEffectFunc)
			: base(null, 0)
		{
		}
	}
}
