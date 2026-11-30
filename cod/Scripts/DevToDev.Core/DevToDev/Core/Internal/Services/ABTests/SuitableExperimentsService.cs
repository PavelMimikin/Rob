using System.Collections.Generic;
using DevToDev.Core.Internal.Backends.Json.Identification;
using DevToDev.Core.Internal.Domain.Constants.ABTests;
using DevToDev.Core.Internal.Domain.Entities.ABTests;
using DevToDev.Core.Internal.Domain.Entities.Events;
using DevToDev.Core.Internal.Domain.Models.ABTests;
using DevToDev.Core.Internal.Managers;
using DevToDev.Core.Internal.Storages;
using DevToDev.Core.Internal.Storages.Entries;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Services.ABTests
{
	internal class SuitableExperimentsService : ISuitableExperimentsService
	{
		private readonly IStateManager stateManager;

		private readonly IABTestsManager abTestsManager;

		private readonly IRepository<ABTestsExperimentEntity> abTestsExperimentRepository;

		private readonly IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository;

		private List<ABTestsExperimentMaskEntity> experimentsMasks;

		private List<long> temporaryProcessedExperimentIds;

		public ABTestsAudienceStateEntity AudienceState { get; set; }

		public SuitableExperimentsService(IStateManager stateManager, IABTestsManager abTestsManager, IRepository<ABTestsExperimentEntity> abTestsExperimentRepository, IRepository<ABTestsExperimentStateEntity> abTestsExperimentStateRepository)
		{
		}

		public void AddSuitableExperiments(long[] suitableExperimentIds)
		{
		}

		public void ResetAudienceState()
		{
		}

		public void ClearTemporaryProcessedExperiments()
		{
		}

		public long[] GetSuitableExperiments()
		{
			return null;
		}

		public bool HasLocalExperiments()
		{
			return false;
		}

		public void MarkAsProcessed(params long[] experimentIds)
		{
		}

		public void UpdateActiveAudienceState(AudienceLocalData localData, PeopleEventEntity peopleData, UserDataJson backendUserData)
		{
		}

		public void RemoveAudienceCheckMarks()
		{
		}

		public long[] SearchSuitableExperiments(EventEntry eventEntry)
		{
			return null;
		}

		private List<ABTestsExperimentEntity> GetAllExperiments()
		{
			return null;
		}

		private List<long> GetExperimentStateIdsForActiveUser()
		{
			return null;
		}

		private void UpdateExperimentsMasks()
		{
		}

		private long? CheckCurrentExperiment(EventEntry eventEntry, ABTestsExperimentEntity experiment)
		{
			return null;
		}

		private object SearchCompareValue(ABTestsExperimentConditionEntity condition, ABTestsExperimentEntity experiment, JObject eventJson, string eventCode)
		{
			return null;
		}

		private object SearchAudienceValue(ABTestsExperimentConditionEntity condition)
		{
			return null;
		}

		private object SearchFieldValue(JObject jsonObject, string[] path)
		{
			return null;
		}

		private bool CompareValues(string[] searchPath, object value, ABTestsComparisonEntity comparison)
		{
			return false;
		}

		private bool CheckComparisonResult(ABTestsExperimentConditionsKeys key, int result)
		{
			return false;
		}

		private bool Compare(ABTestsExperimentConditionsKeys key, object value, object compareValue)
		{
			return false;
		}

		private int Compare(object leftValue, object rightValue)
		{
			return 0;
		}

		private bool IsArrayContainsValue(object array, object value)
		{
			return false;
		}

		private object TryCovertValueToTargetType(object target, object value)
		{
			return null;
		}

		private void ResetCheckCondition(ABTestsExperimentEntity experiment, ABTestsConditionTypes conditionsType)
		{
		}
	}
}
