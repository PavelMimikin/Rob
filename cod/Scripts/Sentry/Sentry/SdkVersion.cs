using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;
using Sentry.Internal;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class SdkVersion : ISentryJsonSerializable
	{
		private static readonly Lazy<SdkVersion> InstanceLazy;

		internal static SdkVersion Instance
		{
			get
			{
				return null;
			}
		}

		internal ConcurrentBagLite<SentryPackage> InternalPackages { get; set; }

		internal ConcurrentBagLite<string> Integrations { get; set; }

		public IEnumerable<SentryPackage> Packages
		{
			get
			{
				return null;
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Name
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			[EditorBrowsable(EditorBrowsableState.Never)]
			set;
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string Version
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			[EditorBrowsable(EditorBrowsableState.Never)]
			set;
		}

		public void AddPackage(string name, string version)
		{
		}

		internal void AddPackage(SentryPackage package)
		{
		}

		public void AddIntegration(string integration)
		{
		}

		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger logger)
		{
		}

		public static SdkVersion FromJson(JsonElement json)
		{
			return null;
		}
	}
}
