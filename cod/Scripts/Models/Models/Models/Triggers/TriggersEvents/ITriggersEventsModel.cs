namespace Models.Models.Triggers.TriggersEvents
{
	public interface ITriggersEventsModel
	{
		void TryTriggerKinematicObjectStateChangedEvent(int kinematicObjectEntityId);

		void TryTriggerKinematicObjectsControllerTouchedByWheelEvent(int kinematicObjectsControllerEntityId, int eventSourceEntityId);

		void ClearAllTriggeredEvents();
	}
}
