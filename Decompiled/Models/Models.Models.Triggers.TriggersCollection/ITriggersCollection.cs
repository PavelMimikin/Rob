using System.Collections;
using System.Collections.Generic;
using Models.Models.Triggers.TriggersEvents.Data;
using Models.References.Trigger;

namespace Models.Models.Triggers.TriggersCollection;

public interface ITriggersCollection : IEnumerable<(LocationTriggerDescription, TriggerEventBlackboardData)>, IEnumerable
{
}
