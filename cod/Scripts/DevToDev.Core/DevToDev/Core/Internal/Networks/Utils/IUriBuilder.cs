using System;

namespace DevToDev.Core.Internal.Networks.Utils
{
	internal interface IUriBuilder
	{
		void SetRootUrl(string rootUrl);

		void AppendPathSegment(string pathSegment);

		void SetQueryParameter(string key, object value);

		Uri BuildUri();
	}
}
