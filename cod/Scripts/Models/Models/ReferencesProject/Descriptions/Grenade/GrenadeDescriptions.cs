using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Damage;
using Models.References.Grenade;
using Models.References.Grenade.GrenadeDamage;

namespace Models.ReferencesProject.Descriptions.Grenade
{
	public static class GrenadeDescriptions
	{
		private static readonly Enum<GrenadeDescription> _enum;

		[CompilerGenerated]
		private static readonly GrenadeDescription _003CFragGrenade_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrenadeDescription _003CFlashGrenade_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrenadeDescription _003CSmokeGrenade_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly GrenadeDescription _003CGasGrenade_003Ek__BackingField;

		public static ReadOnlyEnum<GrenadeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static GrenadeDescription FragGrenade
		{
			[CompilerGenerated]
			get
			{
				return _003CFragGrenade_003Ek__BackingField;
			}
		}

		public static GrenadeDescription FlashGrenade
		{
			[CompilerGenerated]
			get
			{
				return _003CFlashGrenade_003Ek__BackingField;
			}
		}

		public static GrenadeDescription SmokeGrenade
		{
			[CompilerGenerated]
			get
			{
				return _003CSmokeGrenade_003Ek__BackingField;
			}
		}

		public static GrenadeDescription GasGrenade
		{
			[CompilerGenerated]
			get
			{
				return _003CGasGrenade_003Ek__BackingField;
			}
		}

		private static GrenadeDescription New(string id, long triggerTimer, IGrenadeInstantDamage instantDamage)
		{
			return null;
		}

		private static GrenadeDescription New(string id, long triggerTimer, float specialEffectsRadius, bool instantBlindSpecialEffect)
		{
			return null;
		}

		private static GrenadeDescription New(string id, long triggerTimer, float specialEffectsRadius, int periodsCount, int periodDuration, bool isPeriodSmokeSpecialEffect)
		{
			return null;
		}

		private static GrenadeDescription New(string id, long triggerTimer, IGrenadeInstantDamage instantDamage, float specialEffectsRadius, int periodsCount, int periodDuration, int periodDamageSpecialEffect, DamageTypeDescription periodDamageTypeSpecialEffect, bool instantBlindSpecialEffect = false, bool isPeriodSmokeSpecialEffect = false)
		{
			return null;
		}
	}
}
