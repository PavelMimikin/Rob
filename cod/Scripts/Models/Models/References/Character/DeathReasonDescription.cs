using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Character
{
	public class DeathReasonDescription : EnumItem
	{
		private static readonly Enum<DeathReasonDescription> _enum;

		[CompilerGenerated]
		private static readonly DeathReasonDescription _003CPlayerDamage_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DeathReasonDescription _003CFallDamage_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DeathReasonDescription _003CVelocityDamage_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DeathReasonDescription _003CDrowned_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DeathReasonDescription _003CUnderLocation_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DeathReasonDescription _003CSuicide_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly DeathReasonDescription _003CDamageZone_003Ek__BackingField;

		public static ReadOnlyEnum<DeathReasonDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static DeathReasonDescription PlayerDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerDamage_003Ek__BackingField;
			}
		}

		public static DeathReasonDescription FallDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CFallDamage_003Ek__BackingField;
			}
		}

		public static DeathReasonDescription VelocityDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CVelocityDamage_003Ek__BackingField;
			}
		}

		public static DeathReasonDescription Drowned
		{
			[CompilerGenerated]
			get
			{
				return _003CDrowned_003Ek__BackingField;
			}
		}

		public static DeathReasonDescription UnderLocation
		{
			[CompilerGenerated]
			get
			{
				return _003CUnderLocation_003Ek__BackingField;
			}
		}

		public static DeathReasonDescription Suicide
		{
			[CompilerGenerated]
			get
			{
				return _003CSuicide_003Ek__BackingField;
			}
		}

		public static DeathReasonDescription DamageZone
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageZone_003Ek__BackingField;
			}
		}

		private DeathReasonDescription(string id)
			: base(null, 0)
		{
		}
	}
}
