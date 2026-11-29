using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers;

public class TimerMarkerModel : IMarkerModel
{
	public long EndTs { get; }

	public Marker Marker { get; }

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

	public bool Loop { get; }

	public TimerMarkerModel(Marker marker, Vector3 position, long endTs)
	{
	}
}
