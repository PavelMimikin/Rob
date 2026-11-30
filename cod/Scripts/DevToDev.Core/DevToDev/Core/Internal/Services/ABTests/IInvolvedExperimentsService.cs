using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal interface IInvolvedExperimentsService
	{
		void CacheExperimentMarker(ABTestsExperimentMarkerEntity involvedExperiments);

		ABTestsExperimentMarkerEntity GetCacheExperimentMarker();

		ABTestsExperimentMarkerEntity TryLoadExperimentMarker();

		void ActivateExperimentMarker();

		void ClearExperimentMarker();

		bool IsMarkedExperimentFound();

		void StartActiveExperiment();

		void StopActiveExperiment();

		bool IsActiveExperimentStarted();

		bool IsUserHasInvolvedGroup(UserEntry user);

		bool IsExperimentTesting(ABTestsExperimentMarkerEntity experimentMarker);
	}
}
