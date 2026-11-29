using System.Runtime.CompilerServices;
using UnityEngine;

namespace Game.Battle.Markers.Spectator;

public class SpectatorMarkerModel : IMarkerModel
{
	public Marker Marker => Marker.Exit;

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

	public SpectatorState State { get; set; }

	public float Progress { get; set; }

	public bool IsProgressFinished { get; set; }

	public SpectatorMarkerModel(Vector3 position, SpectatorState state)
	{
	}
}
