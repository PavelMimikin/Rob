using System;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Controllers
{
	internal interface IEventsController
	{
		Action<EventEntry> EventHandler { get; set; }

		void FreezeEvent(EventEntry eventEntry);

		void ClearFreezedEvent();

		void ProcessEvent(EventEntry eventEntry);

		void RichEventObjects(EventEntry[] eventEntries);

		void SetExperimentMarker(ABTestsExperimentMarkerEntity experimentMarker);

		void StopReportSending();

		void StartReportSending();

		bool IsReportSendingEnable();
	}
}
