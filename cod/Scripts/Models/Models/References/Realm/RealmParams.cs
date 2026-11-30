using System.Runtime.CompilerServices;
using References.Attributes;

namespace Models.References.Realm
{
	[BinarySerializable]
	public class RealmParams
	{
		[CompilerGenerated]
		private readonly int _003CUsersLimit_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CLifetime_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CRecommendedUsersCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly long _003CRecommendedLifetime_003Ek__BackingField;

		public int UsersLimit
		{
			[CompilerGenerated]
			get
			{
				return _003CUsersLimit_003Ek__BackingField;
			}
		}

		public long Lifetime
		{
			[CompilerGenerated]
			get
			{
				return _003CLifetime_003Ek__BackingField;
			}
		}

		public int RecommendedUsersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CRecommendedUsersCount_003Ek__BackingField;
			}
		}

		public long RecommendedLifetime
		{
			[CompilerGenerated]
			get
			{
				return _003CRecommendedLifetime_003Ek__BackingField;
			}
		}

		public RealmParams(int usersLimit, long lifetime, int recommendedUsersCount, long recommendedLifetime)
		{
		}

		public static RealmParams New(int usersLimit, long lifetime, int recommendedUsersCount, long recommendedLifetime)
		{
			return null;
		}
	}
}
