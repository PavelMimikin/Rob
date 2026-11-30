using System;
using System.Runtime.CompilerServices;
using Sentry.Extensibility;

namespace Sentry.Unity.Integrations
{
	internal class UnityBadGatewayExceptionFilter : IExceptionFilter
	{
		[Nullable(1)]
		internal const string Message = "Error: HTTP/1.1 502 Bad Gateway";

		[NullableContext(1)]
		public bool Filter(Exception ex)
		{
			return false;
		}
	}
}
