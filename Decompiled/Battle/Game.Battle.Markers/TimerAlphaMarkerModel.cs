using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers;

public class TimerAlphaMarkerModel : IMarkerModel
{
	public Marker Marker { get; }

	public long FadeDelay { get; }

	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public bool ForceRemove { get; set; }

	public long Duration { get; private set; }

	public long StartTs { get; private set; }

	public bool Loop => false;

	public TimerAlphaMarkerModel(Marker marker, long fadeDelay, Vector3 position, long duration, long startTs)
	{
	}

	public void UpdateData(long duration, long startTs)
	{
	}
}
