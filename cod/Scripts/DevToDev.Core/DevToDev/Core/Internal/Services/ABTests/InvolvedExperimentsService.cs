using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Domain.Models.ABTests;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal class InvolvedExperimentsService : IInvolvedExperimentsService
	{
		private readonly IStateManager stateManager;

		private readonly IABTestsManager abTestsManager;

		private readonly IRepository<ABTestsExperimentEntity> abTestsExperimentRepository;

		private readonly IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository;

		private ABTestsExperimentMarkerEntity experimentMarker;

		private bool isExperimentActivated;

		public InvolvedExperimentsService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ABTestsExperimentEntity> abTestsExperimentRepository, IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository)
		{
		}

		public void ActivateExperimentMarker()
		{
		}

		public void CacheExperimentMarker(ABTestsExperimentMarkerEntity involvedExperiments)
		{
		}

		public void ClearExperimentMarker()
		{
		}

		public ABTestsExperimentMarkerEntity GetCacheExperimentMarker()
		{
			return null;
		}

		public bool IsActiveExperimentStarted()
		{
			return false;
		}

		public bool IsMarkedExperimentFound()
		{
			return false;
		}

		public bool IsUserHasInvolvedGroup(UserEntry user)
		{
			return false;
		}

		public void StartActiveExperiment()
		{
		}

		public void StopActiveExperiment()
		{
		}

		public ABTestsExperimentMarkerEntity TryLoadExperimentMarker()
		{
			return null;
		}

		public bool IsExperimentTesting(ABTestsExperimentMarkerEntity experimentMarker)
		{
			return false;
		}

		private void ResetSearchInvolvedExperiment()
		{
		}

		private ABTestsExperimentStateEntity SearchInvolvedExperimentState()
		{
			return null;
		}

		private ABTestsExperimentStateEntity[] GetExperimentStates(UserEntry user)
		{
			return null;
		}
	}
}
