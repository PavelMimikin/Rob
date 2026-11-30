using DevToDev.Core.Internal.Networks.Platform;
using DevToDev.Core.Internal.Networks.Utils;

namespace DevToDev.Core.Internal.Networks.Internal
{
	internal sealed class RequestBuilder : IRequestBuilder
	{
		private readonly IPlatformHttpRequest platformHttpRequest;

		private readonly IUriBuilder uriBuilder;

		public RequestBuilder(IPlatformHttpRequest platformHttpRequest, IUriBuilder uriBuilder)
		{
		}

		public IRequestBuilder AppendPathSegment(string segment)
		{
			return null;
		}

		public IRequestBuilder SetQueryParameter(string key, object value)
		{
			return null;
		}

		public IRequestBuilder SetContent(BaseRequestContent content)
		{
			return null;
		}

		public IRequest Build()
		{
			return null;
		}
	}
}
