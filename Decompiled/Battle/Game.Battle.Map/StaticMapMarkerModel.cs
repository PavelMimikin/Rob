using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Map;

public class StaticMapMarkerModel : IMapMarkerModel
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

	public StaticMapMarkerModel(Vector3 position, MapMarkerType markerType)
	{
	}
}
