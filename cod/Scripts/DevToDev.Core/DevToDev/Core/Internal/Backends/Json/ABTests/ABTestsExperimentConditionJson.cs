using DevToDev.Core.Internal.Domain.Entities.ABTests;

namespace DevToDev.Core.Internal.Backends.Json.ABTests
{
	internal class ABTestsExperimentConditionJson
	{
		public string EventCode { get; set; }

		public string[] SearchPath { get; set; }

		public ABTestsConditionsTypeJson ConditionsType { get; set; }

		public ABTestsComparisonJson Comparison { get; set; }

		public bool IsChecked { get; set; }

		public ABTestsExperimentConditionEntity ToEntity()
		{
			return null;
		}
	}
}
