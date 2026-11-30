using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;

namespace Models.References
{
	public class PlatformDescription : EnumItem
	{
		private static readonly Enum<PlatformDescription> _enum;

		[CompilerGenerated]
		private static readonly PlatformDescription _003CPc_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly PlatformDescription _003CMobile_003Ek__BackingField;

		public static ReadOnlyEnum<PlatformDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static PlatformDescription Pc
		{
			[CompilerGenerated]
			get
			{
				return _003CPc_003Ek__BackingField;
			}
		}

		public static PlatformDescription Mobile
		{
			[CompilerGenerated]
			get
			{
				return _003CMobile_003Ek__BackingField;
			}
		}

		private PlatformDescription(string id)
			: base(null, 0)
		{
		}

		public static PlatformDescription MergePartyMembersPlatforms(PlatformDescription first, PlatformDescription second)
		{
			return null;
		}

		private static bool IsCombination(PlatformDescription item1, PlatformDescription item2, PlatformDescription value1, PlatformDescription value2)
		{
			return false;
		}
	}
}
