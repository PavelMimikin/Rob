using System;
using DevToDev.Core.Internal.Networks.Internal;

namespace DevToDev.Core.Internal.Networks.Platform
{
	internal interface IPlatformHttpClient : IDisposable
	{
		IPlatformHttpRequest CreateRequest(RequestMethod method);
	}
}
