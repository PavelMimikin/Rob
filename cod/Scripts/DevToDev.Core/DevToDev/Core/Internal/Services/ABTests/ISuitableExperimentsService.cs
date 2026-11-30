using DevToDev.Core.Internal.Backends.Json.Identification;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Domain.Entities.Events;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal interface ISuitableExperimentsService
	{
		ABTestsAudienceStateEntity AudienceState { get; set; }

		void UpdateActiveAudienceState(AudienceLocalData localData, PeopleEventEntity peopleData, UserDataJson backendUserData);

		void RemoveAudienceCheckMarks();

		long[] SearchSuitableExperiments(EventEntry eventEntry);

		void AddSuitableExperiments(long[] suitableExperimentIds);

		long[] GetSuitableExperiments();

		bool HasLocalExperiments();

		void MarkAsProcessed(params long[] experimentIds);

		void ResetAudienceState();

		void ClearTemporaryProcessedExperiments();
	}
}
