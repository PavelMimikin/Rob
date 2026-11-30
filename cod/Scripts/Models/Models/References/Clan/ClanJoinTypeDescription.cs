using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Clan
{
	public class ClanJoinTypeDescription : EnumItem
	{
		private static readonly Enum<ClanJoinTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly ClanJoinTypeDescription _003CFree_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanJoinTypeDescription _003CRequest_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanJoinTypeDescription _003CInvite_003Ek__BackingField;

		public static ReadOnlyEnum<ClanJoinTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ClanJoinTypeDescription Free
		{
			[CompilerGenerated]
			get
			{
				return _003CFree_003Ek__BackingField;
			}
		}

		public static ClanJoinTypeDescription Request
		{
			[CompilerGenerated]
			get
			{
				return _003CRequest_003Ek__BackingField;
			}
		}

		public static ClanJoinTypeDescription Invite
		{
			[CompilerGenerated]
			get
			{
				return _003CInvite_003Ek__BackingField;
			}
		}

		private ClanJoinTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
