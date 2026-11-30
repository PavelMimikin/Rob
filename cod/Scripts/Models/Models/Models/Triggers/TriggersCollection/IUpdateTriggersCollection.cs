using System;
using System.Collections;
using System.Collections.Generic;
using Models.Models.Triggers.TriggersEvents.Data;
using Models.References.Trigger;

namespace Models.Models.Triggers.TriggersCollection
{
	public interface IUpdateTriggersCollection : ITriggersCollection, IEnumerable<ValueTuple<LocationTriggerDescription, TriggerEventBlackboardData>>, IEnumerable
	{
		void Trigger(LocationTriggerDescription trigger, TriggerEventBlackboardData blackboard);

		void Clear();
	}
}
