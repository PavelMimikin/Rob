using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class KillLogReasonDescription : EnumItem
	{
		private static readonly Enum<KillLogReasonDescription> _enum;

		[CompilerGenerated]
		private static readonly KillLogReasonDescription _003CMurdered_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KillLogReasonDescription _003CKnockedOut_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KillLogReasonDescription _003CHandcuffed_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KillLogReasonDescription _003CArrested_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly KillLogReasonDescription _003CKnockoutFinish_003Ek__BackingField;

		public static ReadOnlyEnum<KillLogReasonDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static KillLogReasonDescription Murdered
		{
			[CompilerGenerated]
			get
			{
				return _003CMurdered_003Ek__BackingField;
			}
		}

		public static KillLogReasonDescription KnockedOut
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockedOut_003Ek__BackingField;
			}
		}

		public static KillLogReasonDescription Handcuffed
		{
			[CompilerGenerated]
			get
			{
				return _003CHandcuffed_003Ek__BackingField;
			}
		}

		public static KillLogReasonDescription Arrested
		{
			[CompilerGenerated]
			get
			{
				return _003CArrested_003Ek__BackingField;
			}
		}

		public static KillLogReasonDescription KnockoutFinish
		{
			[CompilerGenerated]
			get
			{
				return _003CKnockoutFinish_003Ek__BackingField;
			}
		}

		private KillLogReasonDescription(string id)
			: base(null, 0)
		{
		}
	}
}
