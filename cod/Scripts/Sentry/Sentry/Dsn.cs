using System;
using System.Runtime.CompilerServices;

namespace Sentry
{
	[NullableContext(1)]
	[Nullable(0)]
	internal sealed class Dsn
	{
		[CompilerGenerated]
		private readonly string _003CSource_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CProjectId_003Ek__BackingField;

		[Nullable(2)]
		[CompilerGenerated]
		private readonly string _003CPath_003Ek__BackingField;

		[Nullable(2)]
		[CompilerGenerated]
		private readonly string _003CSecretKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CPublicKey_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Uri _003CApiBaseUri_003Ek__BackingField;

		public string Source
		{
			[CompilerGenerated]
			get
			{
				return _003CSource_003Ek__BackingField;
			}
		}

		public string ProjectId
		{
			[CompilerGenerated]
			get
			{
				return _003CProjectId_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		public string Path
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CPath_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		public string SecretKey
		{
			[NullableContext(2)]
			[CompilerGenerated]
			get
			{
				return _003CSecretKey_003Ek__BackingField;
			}
		}

		public string PublicKey
		{
			[CompilerGenerated]
			get
			{
				return _003CPublicKey_003Ek__BackingField;
			}
		}

		private Uri ApiBaseUri
		{
			[CompilerGenerated]
			get
			{
				return _003CApiBaseUri_003Ek__BackingField;
			}
		}

		[Nullable(2)]
		[field: Nullable(2)]
		public string OrgId
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			internal set;
		}

		private Dsn(string source, string projectId, [Nullable(2)] string path, [Nullable(2)] string secretKey, string publicKey, Uri apiBaseUri, [Nullable(2)] string orgId = null)
		{
		}

		public Uri GetStoreEndpointUri()
		{
			return null;
		}

		public Uri GetEnvelopeEndpointUri()
		{
			return null;
		}

		public Uri GetOtlpTracesEndpointUri()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		[NullableContext(2)]
		public static bool IsDisabled(string dsn)
		{
			return false;
		}

		public static Dsn Parse(string dsn)
		{
			return null;
		}

		[NullableContext(2)]
		public static Dsn TryParse(string dsn)
		{
			return null;
		}
	}
}
