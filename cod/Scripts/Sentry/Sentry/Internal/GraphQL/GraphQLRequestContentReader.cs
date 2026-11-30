using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.GraphQL
{
	[NullableContext(1)]
	[Nullable(0)]
	internal static class GraphQLRequestContentReader
	{
		private const string OperationNameKey = "operationName";

		private const string QueryKey = "query";

		public static IReadOnlyDictionary<string, object> Read(string requestContent)
		{
			return null;
		}
	}
}
