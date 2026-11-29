using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class RealmScheduleConfig
{
	public long[] TimesSinceWeekStart { get; }

	public long MissedRealmCreateMaxDelay { get; }

	public bool HasTimes => false;

	public RealmScheduleConfig(long[] timesSinceWeekStart, long missedRealmCreateMaxDelay)
	{
	}
}
