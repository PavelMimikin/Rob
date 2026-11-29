using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Map;

public class TimerAlphaMapMarkerModel : IMapMarkerModel
{
	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public MapMarkerType MarkerType { get; }

	public long FadeDelay { get; }

	public long Duration { get; private set; }

	public long MinimapDuration { get; private set; }

	public long StartTs { get; private set; }

	public TimerAlphaMapMarkerModel(MapMarkerType markerType, long fadeDelay, Vector3 position, long duration, long minimapDuration, long startTs)
	{
	}

	public void UpdateData(long duration, long minimapDuration, long startTs)
	{
	}
}
