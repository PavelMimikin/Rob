using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Map;

public class MapInfoMarkerModel : IMapMarkerModel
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

	public Vector3 MarkerPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public MapMarkerType MarkerType { get; }

	public MapInfoMarkerModel(MapMarkerType markerType, Vector3 position, Vector3 markerPosition)
	{
	}
}
