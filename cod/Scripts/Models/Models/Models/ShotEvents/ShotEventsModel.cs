using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Models.Physics.PhysicsBodies;
using Models.Utils.Collections.EventsSet;

namespace Models.Models.ShotEvents
{
	public class ShotEventsModel
	{
		private readonly IEventsSet<ShotEventData> _eventsSet;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public ref ShotEventData GetEvent(int index)
		{
			throw null;
		}

		public void Add(ShotEventType type, int shotOwnerEntityId, PhysicsBodyId colliderBodyId, [In][IsReadOnly] ref Vector3 sourcePosition, [In][IsReadOnly] ref Vector3 hitPosition)
		{
		}

		public void Clear()
		{
		}
	}
}
