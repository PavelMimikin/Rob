using AK.Wwise;
using Core;
using Models.References.Location.LocationTraders;
using UnityEngine;

namespace Game.Battle.Entities.VigilantNPC
{
	public class NpcViewDescriptions : ViewDescriptions<NPCDescription, NpcViewDescription>
	{
		[field: SerializeField]
		public Vector3 MarkerPosOffset { get; private set; }

		[field: SerializeField]
		public Event PoliceCallSound { get; private set; }

		[field: SerializeField]
		public Event AlarmToCallSound { get; private set; }
	}
}
