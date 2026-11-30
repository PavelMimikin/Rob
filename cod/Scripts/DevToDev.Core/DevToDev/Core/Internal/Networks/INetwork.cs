using System;

namespace DevToDev.Core.Internal.Networks
{
	internal interface INetwork : IDisposable
	{
		IRequestBuilder Get(string rootUrl);

		IRequestBuilder Post(string rootUrl);
	}
}
