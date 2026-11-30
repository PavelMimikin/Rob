using System.Collections.Generic;
using DevToDev.Core.External.Tools.Compression;
using DevToDev.Core.Internal.Networks;

namespace DevToDev.Core.Internal.Backends.Json
{
	internal sealed class ContentBuilder : IContentBuilder
	{
		private readonly ICompressor compressor;

		public ContentBuilder(ICompressor compressor)
		{
		}

		public BaseRequestContent GetContent(Identifiers identifiers, Package package)
		{
			return null;
		}

		public BaseRequestContent GetContent(int attempt, Identifiers identifiers)
		{
			return null;
		}

		public BaseRequestContent GetContent(Identifiers identifiers, Versions versions)
		{
			return null;
		}

		public BaseRequestContent CreateReceiptValidationRequestContent(string receipt, string certificate, string deviceId)
		{
			return null;
		}

		private List<RequestHeader> PutHeadersForDeviceId(string deviceId)
		{
			return null;
		}

		private List<RequestHeader> PutHeaders(Identifiers identifiers)
		{
			return null;
		}

		public BaseRequestContent CreateABTestConfigRequestContent(Identifiers identifiers, Versions versions, BackendUserCard userCard)
		{
			return null;
		}

		public BaseRequestContent CreateABTestsInvolvedExperimentsRequestContent(Identifiers identifiers, ABTestsSuitableExperiment[] suitableExperiments)
		{
			return null;
		}
	}
}
