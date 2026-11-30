using System;
using System.Runtime.CompilerServices;
using Sentry.Protocol.Envelopes;

namespace Sentry.Internal.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class RateLimitCategory : IEquatable<RateLimitCategory>
	{
		[CompilerGenerated]
		private readonly string _003CName_003Ek__BackingField;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public bool IsMatchAll
		{
			get
			{
				return false;
			}
		}

		public RateLimitCategory(string name)
		{
		}

		public bool Matches(EnvelopeItem item)
		{
			return false;
		}

		[NullableContext(2)]
		public bool Equals(RateLimitCategory other)
		{
			return false;
		}

		[NullableContext(2)]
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
