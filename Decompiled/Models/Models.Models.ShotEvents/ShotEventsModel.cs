using System.Numerics;
using Models.Physics.PhysicsBodies;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.ShotEvents;

public class ShotEventsModel
{
	private readonly IEventsSet<ShotEventData> _eventsSet;

	public int Count => 0;

	public ref ShotEventData GetEvent(int index)
	{
		throw null;
	}

	public void Add(ShotEventType type, int shotOwnerEntityId, PhysicsBodyId colliderBodyId, in Vector3 sourcePosition, in Vector3 hitPosition)
	{
	}

	public void Clear()
	{
	}
}
