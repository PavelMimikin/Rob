using System.Collections.Generic;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry.Protocol;

public sealed class Response : ISentryJsonSerializable, ICloneable<Response>, IUpdatable<Response>, IUpdatable
{
	public const string Type = "response";

	internal RedactedHeaders? InternalHeaders { get; private set; }

	public long? BodySize { get; set; }

	public string? Cookies { get; set; }

	public object? Data { get; set; }

	public IDictionary<string, string> Headers => null;

	public short? StatusCode { get; set; }

	internal void AddHeaders(IEnumerable<KeyValuePair<string, IEnumerable<string>>> headers)
	{
	}

	public Response Clone()
	{
		return null;
	}

	public void UpdateFrom(Response source)
	{
	}

	public void UpdateFrom(object source)
	{
	}

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static Response FromJson(JsonElement json)
	{
		return null;
	}
}
