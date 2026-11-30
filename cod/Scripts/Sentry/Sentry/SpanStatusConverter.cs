using System;
using System.Net;
using System.Runtime.CompilerServices;

namespace Sentry
{
	internal static class SpanStatusConverter
	{
		[NullableContext(1)]
		public static SpanStatus FromException(Exception exception)
		{
			return SpanStatus.Ok;
		}

		public static SpanStatus FromHttpStatusCode(int code)
		{
			return SpanStatus.Ok;
		}

		public static SpanStatus FromHttpStatusCode(HttpStatusCode code)
		{
			return SpanStatus.Ok;
		}

		public static SpanStatus FromGrpcStatusCode(int code)
		{
			return SpanStatus.Ok;
		}
	}
}
