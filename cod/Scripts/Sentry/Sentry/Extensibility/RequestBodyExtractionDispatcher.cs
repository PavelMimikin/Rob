using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	[Nullable(0)]
	public class RequestBodyExtractionDispatcher : IRequestPayloadExtractor
	{
		private readonly SentryOptions _options;

		private readonly Func<RequestSize> _sizeSwitch;

		[CompilerGenerated]
		private readonly IEnumerable<IRequestPayloadExtractor> _003CExtractors_003Ek__BackingField;

		internal IEnumerable<IRequestPayloadExtractor> Extractors
		{
			[CompilerGenerated]
			get
			{
				return _003CExtractors_003Ek__BackingField;
			}
		}

		public RequestBodyExtractionDispatcher(IEnumerable<IRequestPayloadExtractor> extractors, SentryOptions options, Func<RequestSize> sizeSwitch)
		{
		}

		public object ExtractPayload(IHttpRequest request)
		{
			return null;
		}
	}
}
