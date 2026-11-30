using Models.References.Realm;

namespace Models.Models.Realm
{
	public static class RealmUtils
	{
		public static RealmParams GetRealmParams(RealmVersion realmVersion)
		{
			return null;
		}

		public static bool IsRealmAvailableToJoin(long now, long startTs, int usersCount, RealmVersion realmVersion)
		{
			return false;
		}

		public static bool IsRealmAvailableToJoin(long now, long startTs, int usersCount, long maxLifetime, int maxUsersCount)
		{
			return false;
		}

		public static bool ValidateRealmUsersCount(int usersCount, int maxUsersCount)
		{
			return false;
		}

		public static bool ValidateRealmLifetime(long now, long startTs, long maxLifetime)
		{
			return false;
		}

		public static long CalculateRealmLifeTime(long now, long startTs)
		{
			return 0L;
		}

		public static bool IsRealmLifetimeEnded(long now, long startTs, RealmVersion realmVersion)
		{
			return false;
		}

		public static long CalculateRealmLifeTimeEndTs(long startTs, RealmVersion realmVersion)
		{
			return 0L;
		}

		public static bool HasSchedule(RealmScheduleConfig config)
		{
			return false;
		}

		public static long GetNextScheduleRealmStartTs(long now, RealmScheduleConfig config)
		{
			return 0L;
		}

		public static long GetPreviousScheduleRealmStartTs(long now, RealmScheduleConfig config)
		{
			return 0L;
		}

		public static long GetTimeSinceWeekStart(long now)
		{
			return 0L;
		}
	}
}
