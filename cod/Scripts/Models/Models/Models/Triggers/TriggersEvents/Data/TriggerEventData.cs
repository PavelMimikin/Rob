using System.Collections.Generic;
using Models.References.Trigger;

namespace Models.Models.Triggers.TriggersEvents.Data
{
	public class TriggerEventData
	{
		public bool IsTriggered;

		public readonly HashSet<LocationTriggerDescription> Triggers;

		public readonly TriggerEventBlackboardData Blackboard;

		public void Clear()
		{
		}
	}
}
