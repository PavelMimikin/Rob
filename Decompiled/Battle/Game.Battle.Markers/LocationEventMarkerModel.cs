using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers;

public class LocationEventMarkerModel : IMarkerModel
{
	public Marker Marker { get; }

	public Vector3 Position
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool ForceRemove { get; set; }

	public long StartTimer { get; }

	public long EndTimer { get; }

	public bool IsPreparing { get; }

	public bool IsCargoAtPosition { get; }

	public bool Loop => false;

	public LocationEventMarkerModel(Marker marker, Vector3 position, bool isCargoAtPosition, bool isPreparing, long endTimer, long startTimer)
	{
	}
}
