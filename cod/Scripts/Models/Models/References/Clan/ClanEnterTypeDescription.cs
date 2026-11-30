using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References.Clan
{
	public class ClanEnterTypeDescription : EnumItem
	{
		private static readonly Enum<ClanEnterTypeDescription> _enum;

		[CompilerGenerated]
		private static readonly ClanEnterTypeDescription _003COpen_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanEnterTypeDescription _003CClose_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly ClanEnterTypeDescription _003CRequest_003Ek__BackingField;

		public static ReadOnlyEnum<ClanEnterTypeDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static ClanEnterTypeDescription Open
		{
			[CompilerGenerated]
			get
			{
				return _003COpen_003Ek__BackingField;
			}
		}

		public static ClanEnterTypeDescription Close
		{
			[CompilerGenerated]
			get
			{
				return _003CClose_003Ek__BackingField;
			}
		}

		public static ClanEnterTypeDescription Request
		{
			[CompilerGenerated]
			get
			{
				return _003CRequest_003Ek__BackingField;
			}
		}

		private ClanEnterTypeDescription(string id)
			: base(null, 0)
		{
		}
	}
}
