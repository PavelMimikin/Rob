using System;
using System.Runtime.CompilerServices;

namespace Sentry.Internal
{
	[IsReadOnly]
	internal struct DiscardReasonWithCategory : IEquatable<DiscardReasonWithCategory>, IComparable<DiscardReasonWithCategory>, IComparable
	{
		[CompilerGenerated]
		private readonly DiscardReason _003CReason_003Ek__BackingField;

		[CompilerGenerated]
		private readonly DataCategory _003CCategory_003Ek__BackingField;

		public DiscardReason Reason
		{
			[CompilerGenerated]
			get
			{
				return _003CReason_003Ek__BackingField;
			}
		}

		public DataCategory Category
		{
			[CompilerGenerated]
			get
			{
				return _003CCategory_003Ek__BackingField;
			}
		}

		[NullableContext(1)]
		public DiscardReasonWithCategory(string reason, string category)
		{
			_003CReason_003Ek__BackingField = default(DiscardReason);
			_003CCategory_003Ek__BackingField = default(DataCategory);
		}

		public DiscardReasonWithCategory(DiscardReason reason, DataCategory category)
		{
			_003CReason_003Ek__BackingField = default(DiscardReason);
			_003CCategory_003Ek__BackingField = default(DataCategory);
		}

		public int CompareTo(DiscardReasonWithCategory other)
		{
			return 0;
		}

		[NullableContext(2)]
		public int CompareTo(object obj)
		{
			return 0;
		}

		public bool Equals(DiscardReasonWithCategory other)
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
