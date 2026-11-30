using System;
using DevToDev.Core.Internal.Networks.Platform;
using DevToDev.Core.Internal.Networks.TransportClient;

namespace DevToDev.Core.Internal.Networks
{
	internal sealed class Network : INetwork, IDisposable
	{
		private readonly IPlatformHttpClient platformHttpClient;

		private bool disposed;

		public Network(IHttpTransportClient httpClient)
		{
		}

		public IRequestBuilder Get(string rootUrl)
		{
			return null;
		}

		public IRequestBuilder Post(string rootUrl)
		{
			return null;
		}

		public void Dispose()
		{
		}

		private void EnsureNotDisposed()
		{
		}
	}
}
