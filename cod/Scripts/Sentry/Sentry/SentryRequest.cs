using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class SentryRequest : ISentryJsonSerializable
	{
		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		internal Dictionary<string, string> InternalEnv
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			private set;
		}

		[Nullable(new byte[] { 2, 1, 1 })]
		[field: Nullable(new byte[] { 2, 1, 1 })]
		internal Dictionary<string, string> InternalOther
		{
			get; [param: Nullable(new byte[] { 2, 1, 1 })]
			private set;
		}

		internal RedactedHeaders InternalHeaders { get; private set; }

		public string Url { get; set; }

		public string Method { get; set; }

		public string ApiTarget { get; set; }

		public object Data { get; set; }

		public string QueryString { get; set; }

		public string Cookies { get; set; }

		[Nullable(1)]
		public IDictionary<string, string> Headers
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public IDictionary<string, string> Env
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[Nullable(1)]
		public IDictionary<string, string> Other
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		internal void AddHeaders([Nullable(new byte[] { 1, 0, 1, 1, 1 })] IEnumerable<KeyValuePair<string, IEnumerable<string>>> headers)
		{
		}

		[NullableContext(1)]
		public SentryRequest Clone()
		{
			return null;
		}

		internal void CopyTo(SentryRequest request)
		{
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		[NullableContext(1)]
		public static SentryRequest FromJson(JsonElement json)
		{
			return null;
		}
	}
}
