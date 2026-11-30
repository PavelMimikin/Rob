using System.Collections.Generic;
using Models.Models.Triggers.TriggersCollection;
using Models.Models.Triggers.TriggersEvents.Data;
using Models.References.Trigger;

namespace Models.Models.Triggers.TriggersEvents
{
	public class TriggersEventsModel : ITriggersEventsModel
	{
		private readonly IUpdateTriggersCollection _triggeredCollection;

		private readonly Dictionary<int, TriggerEventData> _kinematicObjectStateChangedEvents;

		private readonly Dictionary<int, TriggerEventData> _kinematicObjectsControllerTouchedByWheelEvents;

		private readonly List<TriggerEventData> _triggeredEventsData;

		public TriggersEventsModel(IUpdateTriggersCollection triggeredCollection)
		{
		}

		public void TryTriggerKinematicObjectStateChangedEvent(int kinematicObjectEntityId)
		{
		}

		public void TryTriggerKinematicObjectsControllerTouchedByWheelEvent(int kinematicObjectsControllerEntityId, int eventSourceEntityId)
		{
		}

		private void TriggerEvent(TriggerEventData eventData)
		{
		}

		public void ClearAllTriggeredEvents()
		{
		}

		public void RegisterEvent(LocationTriggerDescription trigger)
		{
		}

		public void UnregisterEvent(LocationTriggerDescription trigger)
		{
		}

		private void AddTriggerEvent(Dictionary<int, TriggerEventData> triggerEvents, LocationTriggerDescription trigger, int id)
		{
		}

		private void RemoveTriggerEvent(Dictionary<int, TriggerEventData> triggerEvents, LocationTriggerDescription trigger, int id)
		{
		}
	}
}
