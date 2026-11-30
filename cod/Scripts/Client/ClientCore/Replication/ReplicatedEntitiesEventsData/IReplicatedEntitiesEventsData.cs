using Models.Utils.Collections.EventsSet;

namespace ClientCore.Replication.ReplicatedEntitiesEventsData
{
	public interface IReplicatedEntitiesEventsData
	{
		IEventsSet<EnteredEntityEventsData> Entered { get; }

		IEventsSet<LeftEntityEventData> Left { get; }
	}
}
