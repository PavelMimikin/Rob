using UnityEngine;

namespace Game.Battle.Ui.HUD.Compass;

public sealed class CompassAlarmMarkerModel : CompassMarkerModel
{
	public long FadeDelay { get; }

	public long Duration { get; private set; }

	public long StartTs { get; private set; }

	public CompassAlarmMarkerModel(Vector3 worldPosition, long fadeDelay, long duration, long startTs)
	{
	}

	public void UpdateData(long duration, long startTs)
	{
	}
}
