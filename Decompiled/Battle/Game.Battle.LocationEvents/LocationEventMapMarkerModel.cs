using System.Runtime.CompilerServices;
using Game.Battle.Map;
using UnityEngine;

namespace Game.Battle.LocationEvents;

public class LocationEventMapMarkerModel : IMapMarkerModel
{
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

	public MapMarkerType MarkerType { get; }

	public long StartTimer { get; }

	public long EndTimer { get; }

	public bool IsPreparing { get; }

	public bool IsCargoAtPosition { get; }

	public LocationEventMapMarkerModel(Vector3 position, MapMarkerType markerType, bool isCargoAtPosition, bool isPreparing, long endTimer, long startTimer)
	{
	}
}
