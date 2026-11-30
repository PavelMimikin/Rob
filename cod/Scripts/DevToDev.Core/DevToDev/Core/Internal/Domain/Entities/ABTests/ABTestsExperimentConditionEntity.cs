namespace DevToDev.Core.Internal.Domain.Entities.ABTests
{
	internal class ABTestsExperimentConditionEntity
	{
		public string EventCode { get; set; }

		public string[] SearchPath { get; set; }

		public ABTestsConditionTypes ConditionsType { get; set; }

		public ABTestsComparisonEntity Comparison { get; set; }

		public bool IsChecked { get; set; }
	}
}
