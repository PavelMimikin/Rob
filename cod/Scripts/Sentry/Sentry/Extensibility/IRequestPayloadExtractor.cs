using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	public interface IRequestPayloadExtractor
	{
		object ExtractPayload(IHttpRequest request);
	}
}
