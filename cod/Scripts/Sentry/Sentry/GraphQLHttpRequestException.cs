using System;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	internal class GraphQLHttpRequestException : Exception
	{
		public GraphQLHttpRequestException()
		{
		}

		public GraphQLHttpRequestException(string message)
		{
		}

		public GraphQLHttpRequestException(string message, Exception inner)
		{
		}
	}
}
