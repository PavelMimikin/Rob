using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Realm;

namespace Models.ReferencesProject.Descriptions.Realm
{
	public static class TierDescriptions
	{
		private static readonly Enum<TierDescription> _enum;

		[CompilerGenerated]
		private static readonly TierDescription _003CTier1_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TierDescription _003CTier2_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly TierDescription _003CTier3_003Ek__BackingField;

		public static ReadOnlyEnum<TierDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static TierDescription Tier1
		{
			[CompilerGenerated]
			get
			{
				return _003CTier1_003Ek__BackingField;
			}
		}

		public static TierDescription Tier2
		{
			[CompilerGenerated]
			get
			{
				return _003CTier2_003Ek__BackingField;
			}
		}

		public static TierDescription Tier3
		{
			[CompilerGenerated]
			get
			{
				return _003CTier3_003Ek__BackingField;
			}
		}

		private static TierDescription New(string id)
		{
			return null;
		}
	}
}
