using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol;

public sealed class Mechanism : ISentryJsonSerializable
{
	public static readonly string HandledKey;

	public static readonly string MechanismKey;

	public static readonly string DescriptionKey;

	public static readonly string TerminalKey;

	private const string DefaultType = "generic";

	private string _type;

	internal Dictionary<string, object>? InternalData { get; private set; }

	internal Dictionary<string, object>? InternalMeta { get; private set; }

	public string Type
	{
		get
		{
			return null;
		}
		[param: AllowNull]
		set
		{
		}
	}

	public string? Description { get; set; }

	public string? Source { get; set; }

	public string? HelpLink { get; set; }

	public bool? Handled { get; set; }

	public bool? Terminal { get; internal set; }

	public bool Synthetic { get; set; }

	public bool IsExceptionGroup { get; set; }

	public int? ExceptionId { get; set; }

	public int? ParentId { get; set; }

	public IDictionary<string, object> Meta => null;

	public IDictionary<string, object> Data => null;

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public static Mechanism FromJson(JsonElement json)
	{
		return null;
	}

	internal bool IsDefaultOrEmpty()
	{
		return false;
	}
}
