using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Knockout
{
	public class KnockoutPhaseDescription : EnumItem
	{
		private static readonly Enum<KnockoutPhaseDescription> _enum;

		[CompilerGenerated]
		private static readonly KnockoutPhaseDescription _003CKnockedOut_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KnockoutPhaseDescription _003CDelayAfterRevive_003Ek__BackingField;

		public static ReadOnlyEnum<KnockoutPhaseDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static KnockoutPhaseDescription KnockedOut
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockedOut_003Ek__BackingField;
			}
		}

		public static KnockoutPhaseDescription DelayAfterRevive
		{
			[CompilerGenerated]
			get
			{
				return _003CDelayAfterRevive_003Ek__BackingField;
			}
		}

		private KnockoutPhaseDescription(string id)
			: base(null, 0)
		{
		}
	}
}
