using System;
using System.Collections.Generic;

namespace Sentry.Extensibility;

public class RequestBodyExtractionDispatcher : IRequestPayloadExtractor
{
	private readonly SentryOptions _options;

	private readonly Func<RequestSize> _sizeSwitch;

	internal IEnumerable<IRequestPayloadExtractor> Extractors { get; }

	public RequestBodyExtractionDispatcher(IEnumerable<IRequestPayloadExtractor> extractors, SentryOptions options, Func<RequestSize> sizeSwitch)
	{
	}

	public object ExtractPayload(IHttpRequest request)
	{
		return null;
	}
}
