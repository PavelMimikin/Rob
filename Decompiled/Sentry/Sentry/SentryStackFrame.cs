using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry;

[DebuggerDisplay("{Function}")]
public sealed class SentryStackFrame : ISentryJsonSerializable
{
	private static readonly Lazy<PrefixOrPatternMatcher> LazyModuleMatcher;

	private static readonly Lazy<DelimitedPrefixOrPatternMatcher> LazyFunctionMatcher;

	internal List<string>? InternalPreContext { get; private set; }

	internal List<string>? InternalPostContext { get; private set; }

	internal Dictionary<string, string>? InternalVars { get; private set; }

	internal List<int>? InternalFramesOmitted { get; private set; }

	internal bool IsCodeLocation { get; set; }

	public string? FileName { get; set; }

	public string? Function { get; set; }

	public string? Module { get; set; }

	public int? LineNumber { get; set; }

	public int? ColumnNumber { get; set; }

	public string? AbsolutePath { get; set; }

	public string? ContextLine { get; set; }

	public IList<string> PreContext => null;

	public IList<string> PostContext => null;

	public bool? InApp { get; set; }

	public IDictionary<string, string> Vars => null;

	public IList<int> FramesOmitted => null;

	public string? Package { get; set; }

	public string? Platform { get; set; }

	public long? ImageAddress { get; set; }

	public long? SymbolAddress { get; set; }

	public long? InstructionAddress { get; set; }

	public string? AddressMode { get; set; }

	public long? FunctionId { get; set; }

	public void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger? logger)
	{
	}

	public void ConfigureAppFrame(SentryOptions options)
	{
	}

	private void ConfigureAppFrame(SentryOptions options, string parameter, IStringOrRegexMatcher matcher)
	{
	}

	public static SentryStackFrame FromJson(JsonElement json)
	{
		return null;
	}
}
