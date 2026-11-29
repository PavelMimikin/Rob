using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Sentry;

internal class GraphQLRequestContent
{
	private static readonly Regex Expression;

	private static JsonSerializerOptions SerializerOptions => null;

	private IReadOnlyDictionary<string, object> Items { get; }

	internal string? RequestContent { get; }

	public string? Query { get; }

	public string? OperationName { get; }

	public string? OperationType { get; }

	public GraphQLRequestContent(string? requestContent, SentryOptions? options = null)
	{
	}

	public string OperationNameOrFallback()
	{
		return null;
	}

	public string OperationTypeOrFallback()
	{
		return null;
	}
}
