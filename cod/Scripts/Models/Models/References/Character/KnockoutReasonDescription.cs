using System.Runtime.CompilerServices;
using Framework.Core.Identified;

namespace Models.References.Character
{
	public class KnockoutReasonDescription : Identified
	{
		[CompilerGenerated]
		private static readonly KnockoutReasonDescription _003CPlayerDamage_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KnockoutReasonDescription _003CFallDamage_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KnockoutReasonDescription _003CVelocityDamage_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KnockoutReasonDescription _003CStaminaDamage_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KnockoutReasonDescription _003CDamageZone_003Ek__BackingField;

		public static KnockoutReasonDescription PlayerDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CPlayerDamage_003Ek__BackingField;
			}
		}

		public static KnockoutReasonDescription FallDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CFallDamage_003Ek__BackingField;
			}
		}

		public static KnockoutReasonDescription VelocityDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CVelocityDamage_003Ek__BackingField;
			}
		}

		public static KnockoutReasonDescription StaminaDamage
		{
			[CompilerGenerated]
			get
			{
				return _003CStaminaDamage_003Ek__BackingField;
			}
		}

		public static KnockoutReasonDescription DamageZone
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageZone_003Ek__BackingField;
			}
		}

		private KnockoutReasonDescription(string id)
			: base(null)
		{
		}
	}
}
