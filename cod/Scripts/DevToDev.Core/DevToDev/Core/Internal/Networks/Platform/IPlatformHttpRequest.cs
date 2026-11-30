using System;
using System.Threading.Tasks;

namespace DevToDev.Core.Internal.Networks.Platform
{
	internal interface IPlatformHttpRequest
	{
		void SetUri(Uri uri);

		void SetContent(BaseRequestContent content);

		Task<Response> Send();
	}
}
