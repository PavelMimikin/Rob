using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry.Protocol
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class Mechanism : ISentryJsonSerializable
	{
		public static readonly string HandledKey;

		public static readonly string MechanismKey;

		public static readonly string DescriptionKey;

		public static readonly string TerminalKey;

		private const string DefaultType = "generic";

		private string _type;

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		internal Dictionary<string, object> InternalData
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			private set;
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		internal Dictionary<string, object> InternalMeta
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			private set;
		}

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

		[Nullable(2)]
		[field: Nullable(2)]
		public string Description
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Source
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string HelpLink
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		public bool? Handled { get; set; }

		public bool? Terminal { get; internal set; }

		public bool Synthetic { get; set; }

		public bool IsExceptionGroup { get; set; }

		public int? ExceptionId { get; set; }

		public int? ParentId { get; set; }

		public IDictionary<string, object> Meta
		{
			get
			{
				return null;
			}
		}

		public IDictionary<string, object> Data
		{
			get
			{
				return null;
			}
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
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
}
