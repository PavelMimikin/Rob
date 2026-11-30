using System;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Controllers
{
	internal class EventsController : IEventsController
	{
		private bool sendingStatus;

		private ABTestsExperimentMarkerEntity marker;

		private long? freezedEventId;

		public Action<EventEntry> EventHandler { get; set; }

		public void ClearFreezedEvent()
		{
		}

		public void FreezeEvent(EventEntry eventEntry)
		{
		}

		public bool IsReportSendingEnable()
		{
			return false;
		}

		public void ProcessEvent(EventEntry eventEntry)
		{
		}

		public void RichEventObjects(EventEntry[] eventEntries)
		{
		}

		public void SetExperimentMarker(ABTestsExperimentMarkerEntity experimentMarker)
		{
		}

		public void StartReportSending()
		{
		}

		public void StopReportSending()
		{
		}
	}
}
