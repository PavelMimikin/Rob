using DevToDev.Core.Internal.Domain.Entities.ABTests;

namespace DevToDev.Core.Internal.Backends.Json.ABTests
{
	internal static class ABTestsConditionsTypeJsonExtension
	{
		public static ABTestsConditionTypes ToEntity(this ABTestsConditionsTypeJson value)
		{
			return ABTestsConditionTypes.Backend;
		}
	}
}
