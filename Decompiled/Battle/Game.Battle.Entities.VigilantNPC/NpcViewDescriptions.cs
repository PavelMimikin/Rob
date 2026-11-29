using System.Runtime.CompilerServices;
using AK.Wwise;
using Core;
using Models.References.Location.LocationTraders;
using UnityEngine;

namespace Game.Battle.Entities.VigilantNPC;

public class NpcViewDescriptions : ViewDescriptions<NPCDescription, NpcViewDescription>
{
	[field: SerializeField]
	public Vector3 MarkerPosOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[field: SerializeField]
	public Event PoliceCallSound { get; private set; }

	[field: SerializeField]
	public Event AlarmToCallSound { get; private set; }
}
