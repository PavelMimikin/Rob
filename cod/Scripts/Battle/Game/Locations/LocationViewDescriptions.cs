using AK.Wwise;
using Core;
using Models.References.Location;
using UnityEngine;

namespace Game.Locations
{
	public class LocationViewDescriptions : ViewDescriptions<LocationDescription, LocationViewDescription>
	{
		[field: SerializeField]
		public Event CoastlineSound { get; private set; }

		[field: SerializeField]
		public State InsideRoomState { get; private set; }

		[field: SerializeField]
		public State OutsideRoomState { get; private set; }
	}
}
