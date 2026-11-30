using System;
using System.Runtime.CompilerServices;

namespace Sentry.PlatformAbstractions
{
	[NullableContext(2)]
	[Nullable(0)]
	public class SentryRuntime : IEquatable<SentryRuntime>
	{
		[Nullable(1)]
		private static Lazy<SentryRuntime> _currentRuntime;

		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CRaw_003Ek__BackingField;

		[CompilerGenerated]
		private readonly string _003CIdentifier_003Ek__BackingField;

		[Nullable(1)]
		public static SentryRuntime Current
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public string Version
		{
			[CompilerGenerated]
			get
			{
				return _003CVersion_003Ek__BackingField;
			}
		}

		public string Raw
		{
			[CompilerGenerated]
			get
			{
				return _003CRaw_003Ek__BackingField;
			}
		}

		public string Identifier
		{
			[CompilerGenerated]
			get
			{
				return _003CIdentifier_003Ek__BackingField;
			}
		}

		public SentryRuntime(string name = null, string version = null, string raw = null, string identifier = null)
		{
		}

		public override string ToString()
		{
			return null;
		}

		public bool Equals(SentryRuntime other)
		{
			return false;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
