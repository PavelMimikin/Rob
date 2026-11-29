using References.Attributes;

namespace Models.References.SecurityAlarm;

[BinarySerializable]
public class AlarmCameraConfig
{
	public int MaxProgress { get; }

	public int TickProgressHeatAmount { get; }

	public int TickProgressChillAmount { get; }

	public AlarmCameraConfig(int maxProgress, int tickProgressHeatAmount, int tickProgressChillAmount)
	{
	}
}
