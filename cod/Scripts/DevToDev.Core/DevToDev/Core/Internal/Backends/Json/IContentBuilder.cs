using DevToDev.Core.Internal.Networks;

namespace DevToDev.Core.Internal.Backends.Json
{
	internal interface IContentBuilder
	{
		BaseRequestContent GetContent(int attempt, Identifiers identifiers);

		BaseRequestContent GetContent(Identifiers identifiers, Versions versions);

		BaseRequestContent GetContent(Identifiers identifiers, Package package);

		BaseRequestContent CreateReceiptValidationRequestContent(string receipt, string certificate, string deviceId);

		BaseRequestContent CreateABTestConfigRequestContent(Identifiers identifiers, Versions versions, BackendUserCard userCard);

		BaseRequestContent CreateABTestsInvolvedExperimentsRequestContent(Identifiers identifiers, ABTestsSuitableExperiment[] suitableExperiments);
	}
}
