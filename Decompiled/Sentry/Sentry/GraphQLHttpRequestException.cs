using System;

namespace Sentry;

internal class GraphQLHttpRequestException : Exception
{
	public GraphQLHttpRequestException()
	{
	}

	public GraphQLHttpRequestException(string? message)
	{
	}

	public GraphQLHttpRequestException(string? message, Exception? inner)
	{
	}
}
