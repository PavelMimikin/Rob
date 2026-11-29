using System;
using System.Net;

namespace Sentry;

internal static class SpanStatusConverter
{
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
