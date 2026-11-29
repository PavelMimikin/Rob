using System.Runtime.CompilerServices;
using Models.References.Grenade;
using UnityEngine;

namespace Game.Battle.Markers;

public class GrenadeMarkerModel : IMarkerModel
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

	public GrenadeDescription GrenadeDescription { get; }

	public bool IsFar { get; set; }

	public GrenadeMarkerModel(Vector3 position, GrenadeDescription grenadeDescription, bool isFar)
	{
	}
}
