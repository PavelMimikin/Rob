using System.Runtime.CompilerServices;

namespace Sentry.Extensibility
{
	[NullableContext(1)]
	[Nullable(0)]
	public abstract class BaseRequestPayloadExtractor : IRequestPayloadExtractor
	{
		public object ExtractPayload(IHttpRequest request)
		{
			return null;
		}

		protected abstract bool IsSupported(IHttpRequest request);

		protected abstract object DoExtractPayLoad(IHttpRequest request);
	}
}
