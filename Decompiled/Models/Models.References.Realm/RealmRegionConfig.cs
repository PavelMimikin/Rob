using References.Attributes;

namespace Models.References.Realm;

[BinarySerializable]
public class RealmRegionConfig
{
	public RealmScheduleConfig ScheduleConfig { get; }

	public RealmRegionConfig(RealmScheduleConfig scheduleConfig)
	{
	}
}
