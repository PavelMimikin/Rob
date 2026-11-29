using Models.Utils.Collections.EventsSet;

namespace ClientCore.Replication.ReplicatedEntitiesEventsData;

public class ReplicatedEntitiesEventsData : IReplicatedEntitiesEventsData
{
	public IEventsSet<EnteredEntityEventsData> Entered { get; }

	public IEventsSet<LeftEntityEventData> Left { get; }
}
