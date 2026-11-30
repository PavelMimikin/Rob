using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[IsReadOnly]
	internal struct DiscardReason : IEnumeration<DiscardReason>, IEquatable<DiscardReason>, IComparable<DiscardReason>, IEnumeration, IComparable
	{
		public static DiscardReason BeforeSend;

		public static DiscardReason BufferOverflow;

		public static DiscardReason CacheOverflow;

		public static DiscardReason EventProcessor;

		public static DiscardReason NetworkError;

		public static DiscardReason QueueOverflow;

		public static DiscardReason SendError;

		public static DiscardReason RateLimitBackoff;

		public static DiscardReason SampleRate;

		public static DiscardReason Backpressure;

		[Nullable(1)]
		private readonly string _value;

		[Nullable(1)]
		string IEnumeration.Value
		{
			[NullableContext(1)]
			get
			{
				return null;
			}
		}

		[NullableContext(1)]
		public DiscardReason(string value)
		{
			_value = null;
		}

		public DiscardReasonWithCategory WithCategory(DataCategory category)
		{
			return default(DiscardReasonWithCategory);
		}

		public int CompareTo(DiscardReason other)
		{
			return 0;
		}

		[NullableContext(2)]
		public int CompareTo(object obj)
		{
			return 0;
		}

		public bool Equals(DiscardReason other)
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

		[NullableContext(1)]
		public override string ToString()
		{
			return null;
		}
	}
}
