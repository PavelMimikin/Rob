using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers;

public class DefaultMarkerModel : IMarkerModel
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

	public bool Loop { get; }

	public DefaultMarkerModel(Marker marker, Vector3 position, bool loop = false)
	{
	}
}
