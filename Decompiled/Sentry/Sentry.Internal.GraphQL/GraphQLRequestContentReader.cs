using System.Collections.Generic;

namespace Sentry.Internal.GraphQL;

internal static class GraphQLRequestContentReader
{
	private const string OperationNameKey = "operationName";

	private const string QueryKey = "query";

	public static IReadOnlyDictionary<string, object> Read(string requestContent)
	{
		return null;
	}
}
