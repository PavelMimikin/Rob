using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Sentry.Extensibility;

namespace Sentry
{
	[NullableContext(2)]
	[Nullable(0)]
	public sealed class SentryUser : ISentryJsonSerializable
	{
		private string _id;

		private string _username;

		private string _email;

		private string _ipAddress;

		[Nullable(new byte[] { 2, 1, 1 })]
		private IDictionary<string, string> _other;

		[Nullable(new byte[] { 2, 1 })]
		[field: Nullable(new byte[] { 2, 1 })]
		internal Action<SentryUser> PropertyChanged
		{
			get; [param: Nullable(new byte[] { 2, 1 })]
			set;
		}

		public string Id
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Username
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Email
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string IpAddress
		{
			get
			{
				return null;
			}
			set
			{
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
			[NullableContext(1)]
			set
			{
			}
		}

		[NullableContext(1)]
		public SentryUser Clone()
		{
			return null;
		}

		internal void CopyTo(SentryUser user)
		{
		}

		internal bool HasAnyData()
		{
			return false;
		}

		[NullableContext(1)]
		public void WriteTo(Utf8JsonWriter writer, [Nullable(2)] IDiagnosticLogger _)
		{
		}

		[NullableContext(1)]
		public static SentryUser FromJson(JsonElement json)
		{
			return null;
		}
	}
}
