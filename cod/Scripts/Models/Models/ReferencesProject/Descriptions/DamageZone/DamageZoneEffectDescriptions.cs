using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.DamageZone;

namespace Models.ReferencesProject.Descriptions.DamageZone
{
	public static class DamageZoneEffectDescriptions
	{
		private static readonly Enum<DamageZoneEffectDescription> _enum;

		[CompilerGenerated]
		private static readonly DamageZoneEffectDescription _003CDefault_003Ek__BackingField;

		public static ReadOnlyEnum<DamageZoneEffectDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static DamageZoneEffectDescription Default
		{
			[CompilerGenerated]
			get
			{
				return _003CDefault_003Ek__BackingField;
			}
		}

		private static DamageZoneEffectDescription New(string id, int damage, long damagePeriod, float velocityModifier, bool isBlockSprint, bool isBlockJump)
		{
			return null;
		}
	}
}
