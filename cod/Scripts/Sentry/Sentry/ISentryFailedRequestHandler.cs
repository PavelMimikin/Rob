using System.Net.Http;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	internal interface ISentryFailedRequestHandler
	{
		void HandleResponse(HttpResponseMessage response);
	}
}
