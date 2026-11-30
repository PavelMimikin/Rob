using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	[DebuggerDisplay("{Function}")]
	public sealed class SentryStackFrame : ISentryJsonSerializable
	{
		[Nullable(1)]
		private static readonly Lazy<PrefixOrPatternMatcher> LazyModuleMatcher;

		[Nullable(1)]
		private static readonly Lazy<DelimitedPrefixOrPatternMatcher> LazyFunctionMatcher;

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal List<string> InternalPreContext
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			private set;
		}

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal List<string> InternalPostContext
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			private set;
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		internal Dictionary<string, string> InternalVars
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			private set;
		}

		internal List<int> InternalFramesOmitted { get; private set; }

		internal bool IsCodeLocation { get; set; }

		public string FileName { get; set; }

		public string Function { get; set; }

		public string Module { get; set; }

		public int? LineNumber { get; set; }

		public int? ColumnNumber { get; set; }

		public string AbsolutePath { get; set; }

		public string ContextLine { get; set; }

		[Nullable(1)]
		public IList<string> PreContext
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public IList<string> PostContext
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public bool? InApp { get; set; }

		[Nullable(1)]
		public IDictionary<string, string> Vars
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public IList<int> FramesOmitted
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public string Package { get; set; }

		public string Platform { get; set; }

		public long? ImageAddress { get; set; }

		public long? SymbolAddress { get; set; }

		public long? InstructionAddress { get; set; }

		public string AddressMode { get; set; }

		public long? FunctionId { get; set; }

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public void ConfigureAppFrame(SentryOptions options)
		{
		}

		[NullableContext(1)]
		private void ConfigureAppFrame(SentryOptions options, string parameter, IStringOrRegexMatcher matcher)
		{
		}

		[NullableContext(1)]
		public static SentryStackFrame FromJson(JsonElement json)
		{
			return null;
		}
	}
}
