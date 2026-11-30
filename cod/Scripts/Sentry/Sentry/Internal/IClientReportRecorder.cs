using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[NullableContext(1)]
	internal interface IClientReportRecorder
	{
		void RecordDiscardedEvent(DiscardReason reason, DataCategory category, int quantity = 1);

		[NullableContext(2)]
		ClientReport GenerateClientReport();

		void Load(ClientReport report);
	}
}
