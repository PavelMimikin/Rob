using System.Collections.Generic;

namespace Game.Battle.Sounds
{
	public class LocationSoundsModel
	{
		public readonly List<AkEvent> IncomingEvents;

		public readonly List<AkEvent> RemovingEvents;

		public readonly List<AkRoom> IncomingRooms;

		public readonly List<AkRoom> RemovingRooms;

		public readonly List<AkSurfaceReflector> IncomingSurfaceReflectors;

		public readonly List<AkSurfaceReflector> RemovingSurfaceReflectors;

		public readonly List<AkRoomPortal> IncomingPortals;

		public readonly List<AkRoomPortal> RemovingPortals;

		public void AddEvent(AkEvent soundEvent)
		{
		}

		public void RemoveEvent(AkEvent soundEvent)
		{
		}

		public void AddRoom(AkRoom room)
		{
		}

		public void RemoveRoom(AkRoom room)
		{
		}

		public void AddPortal(AkRoomPortal portal)
		{
		}

		public void RemovePortal(AkRoomPortal portal)
		{
		}

		public void AddSurfaceReflector(AkSurfaceReflector surfaceReflector)
		{
		}

		public void RemoveSurfaceReflector(AkSurfaceReflector surfaceReflector)
		{
		}
	}
}
