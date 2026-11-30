using System;
using System.Collections.Generic;

namespace DevToDev.Core.Internal.Networks.TransportClient
{
	internal sealed class HttpRequest : IDisposable
	{
		private bool disposed;

		public Uri RequestUri { get; set; }

		public HttpMethod Method { get; set; }

		public Dictionary<string, string> Headers { get; set; }

		public byte[] Content { get; set; }

		public string ContentType { get; set; }

		internal HttpRequest(HttpMethod method, Uri uri)
		{
		}

		public void Dispose()
		{
		}

		private void Dispose(bool disposing)
		{
		}

		~HttpRequest()
		{
		}
	}
}
