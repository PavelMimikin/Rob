using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Clan
{
	public class ClanLeavingReasonDescription : EnumItem
	{
		private static readonly Enum<ClanLeavingReasonDescription> _enum;

		[CompilerGenerated]
		private static readonly ClanLeavingReasonDescription _003CRequest_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanLeavingReasonDescription _003CKicked_003Ek__BackingField;

		public static ReadOnlyEnum<ClanLeavingReasonDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ClanLeavingReasonDescription Request
		{
			[CompilerGenerated]
			get
			{
				return _003CRequest_003Ek__BackingField;
			}
		}

		public static ClanLeavingReasonDescription Kicked
		{
			[CompilerGenerated]
			get
			{
				return _003CKicked_003Ek__BackingField;
			}
		}

		private ClanLeavingReasonDescription(string id)
			: base(null, 0)
		{
		}
	}
}
