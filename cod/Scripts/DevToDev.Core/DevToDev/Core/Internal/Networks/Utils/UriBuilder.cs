using System;
using System.Collections.Generic;

namespace DevToDev.Core.Internal.Networks.Utils
{
	internal sealed class UriBuilder : IUriBuilder
	{
		private readonly Dictionary<string, string> queryParameters;

		private readonly List<string> pathSegments;

		private string rootUrl;

		public UriBuilder(string rootUrl)
		{
		}

		public void SetRootUrl(string rootUrl)
		{
		}

		public void AppendPathSegment(string pathSegment)
		{
		}

		public void SetQueryParameter(string key, object value)
		{
		}

		public Uri BuildUri()
		{
			return null;
		}

		private string BuildPath()
		{
			return null;
		}

		private string BuildQuery()
		{
			return null;
		}
	}
}
