using System.Runtime.CompilerServices;
using Models.Utils.Collections.EventsSet;

namespace ClientCore.Replication.ReplicatedEntitiesEventsData
{
	public class ReplicatedEntitiesEventsData : IReplicatedEntitiesEventsData
	{
		[CompilerGenerated]
		private readonly IEventsSet<EnteredEntityEventsData> _003CEntered_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IEventsSet<LeftEntityEventData> _003CLeft_003Ek__BackingField;

		public IEventsSet<EnteredEntityEventsData> Entered
		{
			[CompilerGenerated]
			get
			{
				return _003CEntered_003Ek__BackingField;
			}
		}

		public IEventsSet<LeftEntityEventData> Left
		{
			[CompilerGenerated]
			get
			{
				return _003CLeft_003Ek__BackingField;
			}
		}
	}
}
