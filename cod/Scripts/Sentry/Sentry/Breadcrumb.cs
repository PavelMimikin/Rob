using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	[DebuggerDisplay("Message: {Message}, Type: {Type}")]
	public sealed class Breadcrumb : ISentryJsonSerializable
	{
		[Nullable(new byte[] { 2, 1, 1 })]
		private readonly IReadOnlyDictionary<string, string> _data;

		private readonly string _message;

		private bool _sendDefaultPii;

		[CompilerGenerated]
		private readonly DateTimeOffset _003CTimestamp_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CCategory_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BreadcrumbLevel _003CLevel_003Ek__BackingField;

		public DateTimeOffset Timestamp
		{
			[CompilerGenerated]
			get
			{
				return _003CTimestamp_003Ek__BackingField;
			}
		}

		public string Message
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public string Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		public IReadOnlyDictionary<string, string> Data
		{
			get
			{
				return null;
			}
			[param: Nullable(new byte[] { 2, 1, 1 })]
			private set
			{
			}
		}

		public string Category
		{
			[CompilerGenerated]
			get
			{
				return _003CCategory_003Ek__BackingField;
			}
		}

		public BreadcrumbLevel Level
		{
			[CompilerGenerated]
			get
			{
				return _003CLevel_003Ek__BackingField;
			}
		}

		internal void Redact()
		{
		}

		[NullableContext(1)]
		public Breadcrumb(string message, string type, [Nullable(new byte[] { 2, 1, 1 })] IReadOnlyDictionary<string, string> data = null, [Nullable(2)] string category = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		[EditorBrowsable(EditorBrowsableState.Never)]
		internal Breadcrumb(DateTimeOffset? timestamp = null, string message = null, string type = null, [Nullable(new byte[] { 2, 1, 1 })] IReadOnlyDictionary<string, string> data = null, string category = null, BreadcrumbLevel level = BreadcrumbLevel.Info)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static Breadcrumb FromJson(JsonElement json)
		{
			return null;
		}
	}
}
