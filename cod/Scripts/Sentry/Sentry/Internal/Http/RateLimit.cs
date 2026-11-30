using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Sentry.Internal.Http
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class RateLimit
	{
		[CompilerGenerated]
		private readonly IReadOnlyList<RateLimitCategory> _003CCategories_003Ek__BackingField;

		[Nullable(new byte[] { 2, 1 })]
		[CompilerGenerated]
		private readonly IReadOnlyList<string> _003CNamespaces_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TimeSpan _003CRetryAfter_003Ek__BackingField;

		public IReadOnlyList<RateLimitCategory> Categories
		{
			[CompilerGenerated]
			get
			{
				return _003CCategories_003Ek__BackingField;
			}
		}

		[Nullable(new byte[] { 2, 1 })]
		public IReadOnlyList<string> Namespaces
		{
			[CompilerGenerated]
			get
			{
				return _003CNamespaces_003Ek__BackingField;
			}
		}

		internal bool IsDefaultNamespace
		{
			get
			{
				return false;
			}
		}

		public TimeSpan RetryAfter
		{
			[CompilerGenerated]
			get
			{
				return _003CRetryAfter_003Ek__BackingField;
			}
		}

		public RateLimit(TimeSpan retryAfter, IReadOnlyList<RateLimitCategory> categories, [Nullable(new byte[] { 2, 1 })] IReadOnlyList<string> namespaces = null)
		{
		}

		public static RateLimit Parse(string rateLimitEncoded)
		{
			return null;
		}

		public static IEnumerable<RateLimit> ParseMany(string rateLimitsEncoded)
		{
			return null;
		}
	}
}
