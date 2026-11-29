using System.Runtime.CompilerServices;
using Game.Battle.Map;
using UnityEngine;

namespace Game.Battle.Markers;

public class PartyMarkerModel : IMarkerModel, IPartyMapMarkerModel
{
	public int PartyIndex { get; }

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

	public bool Loop => false;

	public PartyMarkerModel(Marker marker, Vector3 position, int partyIndex)
	{
	}
}
