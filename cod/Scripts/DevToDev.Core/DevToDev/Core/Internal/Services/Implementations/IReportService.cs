using System;
using System.Threading.Tasks;
using DevToDev.Core.External.Tools.Inject;
using DevToDev.Core.Internal.Domain.Entities.Events;

namespace DevToDev.Core.Internal.Services.Implementations
{
	internal interface IReportService : IReleasable
	{
		event Func<bool, Task> OnReportSend;

		void SendFlashEvent(IEventEntity eventEntity);

		void SendBufferedEvents();

		void RemoveAllReports();
	}
}
