using References.Attributes;

namespace Models.References.Building;

[BinarySerializable]
public class SecurityAlarmConfig
{
	public long TriggerDuration { get; }

	public long AlarmDuration { get; }

	public int PanelRepairCoinsReward { get; }

	public SecurityAlarmConfig(long triggerDuration, long alarmDuration, int panelRepairCoinsReward)
	{
	}
}
